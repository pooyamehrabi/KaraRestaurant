$(document).ready(function () {
    toastr.options = { positionClass: "toast-bottom-left", progressBar: true };

    let allReceipts = [], receiptDetails = [];
    let inventoryList = [], supplierList = [], documentTypeList = [], allItems = [];

    // -------------------------
    // Helpers for safe pDatepicker calls
    // -------------------------
    function callPickerMethod($el, method, args) {
        if (!$el || $el.length === 0) return false;

        // Try calling the jQuery plugin interface first: $el.pDatepicker('setDate', arr)
        try {
            if (typeof $el.pDatepicker === "function") {
                // apply with the element as this and arguments: [method, ...args]
                $el.pDatepicker.apply($el, [method].concat(args || []));
                return true;
            }
        } catch (ex) {
            console.warn("pDatepicker plugin call failed (plugin interface):", ex);
        }

        // Fallback: try instance stored in data under common keys
        try {
            const inst =
                $el.data("datepicker") ||
                $el.data("pDatepicker") ||
                $el.data("persianDatepicker") ||
                $el.data("plugin_pDatepicker");

            if (inst && typeof inst[method] === "function") {
                inst[method].apply(inst, args || []);
                return true;
            }
        } catch (ex) {
            console.warn("pDatepicker instance method failed (data instance):", ex);
        }

        // nothing worked
        return false;
    }

    function isValidJalaliArray(arr) {
        return Array.isArray(arr) &&
            arr.length >= 3 &&
            arr.every(n => typeof n === "number" && !Number.isNaN(n));
    }

    function safeSetDate(selector, arr, displayStr) {
        const $el = $(selector);
        if (!isValidJalaliArray(arr)) {
            // اگر آرایه معتبر نیست: فقط پاک کن و مقدار نمایش را ست کن (در صورت وجود)
            safeClearDate(selector);
            if (displayStr != null) $el.val(displayStr);
            return;
        }

        try {
            const ok = callPickerMethod($el, "setDate", [arr]);
            // اگر پلاگین نبود یا اجرا نشد، لااقل نمایش را ست کن
            if (displayStr != null) $el.val(displayStr);
            return ok;
        } catch (ex) {
            console.warn("safeSetDate error:", ex);
            if (displayStr != null) $el.val(displayStr);
            return false;
        }
    }

    function safeClearDate(selector) {
        const $el = $(selector);
        try {
            callPickerMethod($el, "clear", []);
        } catch (ex) {
            console.warn("safeClearDate error:", ex);
        } finally {
            // همواره مقدار ورودی را خالی کن تا UI هم پاک شود
            $el.val("");
        }
    }

    // -------------------------
    // datepicker setup
    // -------------------------
    function initDatePickers() {
        ["#ReceiptDate"].forEach(sel => {
            const $el = $(sel);
            if (!$el.length) return;
            // اگر پلاگین در دسترس است و هنوز نمونه در data ثبت نشده، initialize کن
            try {
                if (typeof $el.pDatepicker === "function") {
                    const inst =
                        $el.data("datepicker") ||
                        $el.data("pDatepicker") ||
                        $el.data("persianDatepicker") ||
                        $el.data("plugin_pDatepicker");
                    if (!inst) {
                        $el.pDatepicker({
                            format: "YYYY/MM/DD",
                            autoClose: true,
                            initialValue: false
                        });
                    }
                }
            } catch (ex) {
                console.warn("initDatePickers failed for", sel, ex);
            }
        });
    }
    function pad2(n) { return n < 10 ? "0" + n : "" + n; }
    function farsiToEnglishDigits(str) {
        if (!str) return str;
        const map = {
            '۰': '0', '۱': '1', '۲': '2', '۳': '3', '۴': '4', '۵': '5',
            '۶': '6', '۷': '7', '۸': '8', '۹': '9', '٠': '0', '١': '1',
            '٢': '2', '٣': '3', '٤': '4', '٥': '5', '٦': '6', '٧': '7',
            '٨': '8', '٩': '9'
        };
        return str.replace(/[۰-۹٠-٩]/g, ch => map[ch] || ch);
    }
    function englishToFarsiDigits(str) {
        if (!str) return str;
        const map = {
            '0': '۰', '1': '۱', '2': '۲', '3': '۳', '4': '۴', '5': '۵',
            '6': '۶', '7': '۷', '8': '۸', '9': '۹'
        };
        return str.replace(/[0-9]/g, ch => map[ch] || ch);
    }
    function isoToPersianArray(iso) {
        if (!iso || iso.startsWith("0001-01-01")) return null;
        const [y, m, d] = iso.split("T")[0].split("-").map(x => +x);
        if (y <= 0) return null;
        const [jy, jm, jd] = gregorianToJalali(y, m, d);
        return [jy, jm, jd];
    }
    function isoToPersian(iso) {
        const arr = isoToPersianArray(iso);
        if (!arr) return "";
        const englishStr = `${arr[0]}/${pad2(arr[1])}/${pad2(arr[2])}`;
        return englishToFarsiDigits(englishStr);
    }
    function gregorianToJalali(gy, gm, gd) {
        const g_d_m = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        const j_d_m = [31, 31, 31, 31, 31, 31, 30, 30, 30, 30, 30, 29];
        gy -= 1600; gm -= 1; gd -= 1;
        let g_day_no = 365 * gy + Math.floor((gy + 3) / 4) - Math.floor((gy + 99) / 100) + Math.floor((gy + 399) / 400);
        for (let i = 0; i < gm; ++i) g_day_no += g_d_m[i];
        if (gm > 1 && ((gy + 1600) % 4 === 0 && ((gy + 1600) % 100 !== 0 || (gy + 1600) % 400 === 0))) g_day_no++;
        g_day_no += gd;
        let j_day_no = g_day_no - 79;
        const j_np = Math.floor(j_day_no / 12053);
        j_day_no %= 12053;
        let jy = 979 + 33 * j_np + 4 * Math.floor(j_day_no / 1461);
        j_day_no %= 1461;
        if (j_day_no >= 366) {
            jy += Math.floor((j_day_no - 1) / 365);
            j_day_no = (j_day_no - 1) % 365;
        }
        let jm = 0;
        while (jm < 11 && j_day_no >= j_d_m[jm]) {
            j_day_no -= j_d_m[jm++];
        }
        const jd = j_day_no + 1;
        return [jy, jm + 1, jd];
    }
    function jalaliToGregorian(jy, jm, jd) {
        const g_d_m = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        const j_d_m = [31, 31, 31, 31, 31, 31, 30, 30, 30, 30, 30, 29];
        jy -= 979; jm -= 1; jd -= 1;
        let j_day_no = 365 * jy + Math.floor(jy / 33) * 8 + Math.floor(((jy % 33) + 3) / 4);
        for (let i = 0; i < jm; ++i) j_day_no += j_d_m[i];
        j_day_no += jd;
        let g_day_no = j_day_no + 79;
        let gy = 1600 + 400 * Math.floor(g_day_no / 146097);
        g_day_no %= 146097;
        let leap = true;
        if (g_day_no >= 36525) {
            g_day_no--;
            gy += 100 * Math.floor(g_day_no / 36524);
            g_day_no %= 36524;
            if (g_day_no >= 365) g_day_no++;
            else leap = false;
        }
        gy += 4 * Math.floor(g_day_no / 1461);
        g_day_no %= 1461;
        if (g_day_no >= 366) {
            leap = false;
            g_day_no--;
            gy += Math.floor(g_day_no / 365);
            g_day_no %= 365;
        }
        let gm = 0;
        while (gm < 11 && g_day_no >= (g_d_m[gm] + (gm === 1 && leap ? 1 : 0))) {
            g_day_no -= (g_d_m[gm] + (gm === 1 && leap ? 1 : 0));
            gm++;
        }
        const gd = g_day_no + 1;
        return [gy, gm + 1, gd];
    }

    //================ INIT =================
    initDatePickers();
    loadTable();
    loadDropDowns();
    loadItems();

    $("#modalReceipt").on("hidden.bs.modal", function () { resetForm(); resetValidation(); });

    //================ CRUD =================
    $("#btnAdd").click(function () {
        resetForm(); resetValidation();
        $("#tblReceipt tr").removeClass("selected-row");
        $("#SelectedReceiptId").val("");
        $("#modalReceipt .modal-title").text("افزودن رسید");
        $("#modalReceipt").modal("show");
    });
    $("#btnEdit").click(function () {
        const id = $("#SelectedReceiptId").val();
        if (!id) return toastr.warning("لطفاً یک ردیف را انتخاب کنید.");
        resetValidation();
        fillForm(id, () => {
            $("#modalReceipt .modal-title").text("ویرایش رسید");
            $("#modalReceipt").modal("show");
        });
    });
    $("#btnDelete").click(() => {
        const id = $("#SelectedReceiptId").val();
        if (!id) return toastr.warning("لطفاً یک ردیف را انتخاب کنید.");
        $("#modalDelete").modal("show");
    });
    $("#confirmDelete").click(() => {
        const id = $("#SelectedReceiptId").val();
        $.ajax({ url: `/api/Receipt/delete/${id}`, method: "DELETE" })
            .done(() => { toastr.success("حذف با موفقیت"); $("#modalDelete").modal("hide"); loadTable(); })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف"));
    });
    $("#formReceipt").submit(function (e) {
        e.preventDefault();

        if (receiptDetails.length === 0) {
            toastr.error("جزئیات سند را وارد نمایید سپس سند را ثبت نمایید.");
            return;
        }
        const selectedId = $("#SelectedReceiptId").val();
        const isEdit = !!selectedId;
        const dto = {
            ReceiptId: isEdit ? selectedId : "00000000-0000-0000-0000-000000000000",
            ReceiptNo: +$("#ReceiptNo").val(),
            InventoryId: getIdByName($("#InventoryName").val(), inventoryList, "inventoryId", "inventoryName") || 0,
            SupplierId: getIdByName($("#SupplierName").val(), supplierList, "supplierId", "supplierName") || 0,
            DocumentTypeId: getIdByName($("#DocumentTypeName").val(), documentTypeList, "documentTypeId", "documentTypeName") || 0,
            ReceiptDate: farsiToEnglishDigits($("#ReceiptDate").val().trim()) || null,
            Description: $("#Description").val().trim() || null,
            receiptDetailDtos: receiptDetails.map(d => ({
                itemId: parseInt(d.itemId || 0),
                amount: parseFloat(d.amount || 0),
                unit: d.unit || "",
                description: d.description || ""
            }))
        };
        $.ajax({
            url: isEdit ? "/api/Receipt/update" : "/api/Receipt/add",
            method: isEdit ? "PUT" : "POST",
            contentType: "application/json",
            data: JSON.stringify(dto)
        }).done(res => {
            toastr.success(res?.message || (isEdit ? "ویرایش موفق" : "افزودن موفق"));
            $("#modalReceipt").modal("hide");
            loadTable();
        }).fail(xhr => handleValidationErrors(xhr));
    });

    // Search
    $("#txtSearch").on("input", function () {
        const q = $(this).val().trim().toLowerCase();
        const filtered = !q ? allReceipts : allReceipts.filter(r =>
            (`${r.receiptNo} ${r.inventoryName} ${r.supplierName} ${r.documentTypeName}`).toLowerCase().includes(q));
        renderTable(filtered);
    });

    // Load Table
    function loadTable() {
        $.get("/api/Receipt/all").done(res => {
            allReceipts = res || [];
            renderTable(allReceipts);
        }).fail(() => toastr.error("خطا در بارگذاری رسیدها"));
    }

    function renderTable(data) {
        const tbody = $("#tblReceipt tbody").empty();
        data.forEach(r => {
            const tr = $("<tr>")
                .append(`<td>${r.receiptNo}</td>`)
                .append(`<td>${r.inventoryName || getNameById(r.inventoryId, inventoryList, "inventoryName") || ""}</td>`)
                .append(`<td>${r.supplierName || getNameById(r.supplierId, supplierList, "supplierName") || ""}</td>`)
                .append(`<td>${r.documentTypeName || getNameById(r.documentTypeId, documentTypeList, "documentTypeName") || ""}</td>`)
                .append(`<td>${isoToPersian(r.receiptDate)}</td>`)
                .append(`<td>${r.description || ""}</td>`)
                .click(function () {
                    $("#tblReceipt tr").removeClass("selected-row");
                    $(this).addClass("selected-row");

                    if (!$("#SelectedReceiptId").length) {
                        $("body").append('<input type="hidden" id="SelectedReceiptId" />');
                    }
                    $("#SelectedReceiptId").val(r.receiptId);
                });
            tbody.append(tr);
        });
    }

    function loadDropDowns(callback) {
        $.get("/api/Inventory/all").done(res => { inventoryList = res || []; createDropdown("#InventoryName", inventoryList, "inventoryName"); });
        $.get("/api/Supplier/all").done(res => { supplierList = res || []; createDropdown("#SupplierName", supplierList, "supplierName"); });
        $.get("/api/DocumentType/all").done(res => { documentTypeList = res || []; createDropdown("#DocumentTypeName", documentTypeList, "documentTypeName"); })
            .always(() => { if (callback) callback(); });
    }

    function loadItems(callback) {
        $.get("/api/Item/all").done(res => { allItems = res || []; if (callback) callback(); });
    }

    function getIdByName(name, list, idField, textField) {
        const found = list.find(x => x[textField] === name);
        return found ? found[idField] : null;
    }

    function getNameById(id, list, textField) {
        const idField = textField.replace('Name', 'Id');
        const found = list.find(x => x[idField] == id);
        return found ? found[textField] : null;
    }

    function createDropdown(selector, data, textField) {
        const $input = $(selector).attr("autocomplete", "off").wrap("<div class='position-relative w-100'></div>");
        const $menu = $("<ul class='dropdown-menu w-100 position-absolute autocomplete-fix'></ul>").appendTo($input.parent());
        data.forEach(item => $menu.append(`<li><a href="#" class="dropdown-item">${item[textField]}</a></li>`));
        $input.on("focus input", function () {
            const val = $(this).val().toLowerCase();
            $menu.find("a").each(function () { $(this).parent().toggle($(this).text().toLowerCase().includes(val)); });
            $menu.addClass("show");
        });
        $menu.on("click", "a", function (e) { e.preventDefault(); $input.val($(this).text()); $menu.removeClass("show"); });
        $(document).on("click", e => { if (!$(e.target).closest($input.parent()).length) $menu.removeClass("show"); });
    }

    //================ FORM FILL =================
    function fillForm(id, cb) {
        $.get(`/api/Receipt/${id}`).done(r => {
            $("#ReceiptId").val(r.receiptId);
            $("#ReceiptNo").val(r.receiptNo);
            $("#InventoryName").val(r.inventoryName);
            $("#SupplierName").val(r.supplierName);
            $("#DocumentTypeName").val(r.documentTypeName);
            $("#Description").val(r.description || "");
            if (r.receiptDate && !r.receiptDate.startsWith("0001-01-01")) {
                const bdArray = isoToPersianArray(r.receiptDate);
                const bdFarsi = isoToPersian(r.receiptDate);
                safeSetDate("#ReceiptDate", bdArray, bdFarsi);
            } else {
                safeClearDate("#ReceiptDate");
            }
            receiptDetails = r.receiptDetailDtos || [];
            renderDetailsTable();
            cb?.();
        }).fail(() => toastr.error("خطا در دریافت اطلاعات رسید"));
    }

    //================ DETAILS =================
    $("#btnAddDetail").click(() => {
        if (!allItems || allItems.length === 0) { loadItems(() => { receiptDetails.push({ itemId: "", amount: "", unit: "", description: "" }); renderDetailsTable(); }); }
        else { receiptDetails.push({ itemId: "", amount: "", unit: "", description: "" }); renderDetailsTable(); }
    });
    function renderDetailsTable() {
        const tbody = $("#tblReceiptDetails tbody").empty();
        receiptDetails.forEach((d, idx) => {
            const $itemInput = $(`<input type="text" class="form-control" value="${getItemNameById(d.itemId) || ""}" autocomplete="off">`);
            const $menu = $("<ul class='dropdown-menu autocomplete-fix'></ul>").appendTo("body");

            allItems.forEach(it => $menu.append(`<li><a href="#" class="dropdown-item">${it.itemName}</a></li>`));

            $itemInput.on("focus input", function () {
                const offset = $itemInput.offset();
                $menu.css({ top: offset.top + $itemInput.outerHeight(), left: offset.left, width: $itemInput.outerWidth() }).addClass("show");
                const val = $(this).val().toLowerCase();
                $menu.find("a").each(function () { $(this).parent().toggle($(this).text().toLowerCase().includes(val)); });
            });

            $menu.on("click", "a", function (e) {
                e.preventDefault();
                const selectedName = $(this).text();
                $itemInput.val(selectedName);
                const selectedItem = allItems.find(it => it.itemName === selectedName);
                if (selectedItem) {
                    receiptDetails[idx].itemId = selectedItem.itemId;
                    receiptDetails[idx].unit = selectedItem.unit;
                    $(`#unit-${idx}`).val(selectedItem.unit);
                }
                $menu.removeClass("show");
            });

            $(document).on("click", e => { if (!$(e.target).is($itemInput) && !$(e.target).closest($menu).length) $menu.removeClass("show"); });

            $("<tr>")
                .append($("<td>").append($itemInput))
                .append(`<td><input type="number" class="form-control" value="${d.amount || ''}" onchange="updateDetail(${idx}, 'amount', this.value)"></td>`)
                .append(`<td><input id="unit-${idx}" class="form-control" value="${d.unit || ""}" readonly></td>`)
                .append(`<td><input class="form-control" value="${d.description || ""}" onchange="updateDetail(${idx}, 'description', this.value)"></td>`)
                .append(`<td><button type="button" class="btn btn-danger btn-sm" onclick="removeDetail(${idx})">حذف</button></td>`)
                .appendTo(tbody);
        });
    }
    function getItemNameById(id)
    {
        const item = allItems.find(it => it.itemId == id);
        return item ? item.itemName : null;
    }
    window.updateDetail = (idx, field, value) => receiptDetails[idx][field] = value;
    window.removeDetail = idx => { receiptDetails.splice(idx, 1); renderDetailsTable(); };

    //================ MISC =================
    function resetForm()
    {
        $("#formReceipt")[0].reset();
        receiptDetails = [];
        renderDetailsTable();
        $("#ReceiptDate").val("");
        safeClearDate("#ReceiptDate");
    }
    function resetValidation()
    {
        const formEl = $("#formReceipt")[0];
        formEl.classList.remove("was-validated");
        $("#formReceipt .form-control").removeClass("is-invalid is-valid");
        $("#formReceipt .invalid-feedback").text("");
    }

    // 🛠 اصلاح شده: handleValidationErrors با Map و پشتیبانی از جزئیات
    function handleValidationErrors(xhr) {
        $("#formReceipt .form-control").removeClass("is-invalid");
        $("#formReceipt .invalid-feedback").text("");
        let hasErrors = false;

        const res = xhr.responseJSON;
        console.log("Server Validation Response:", res);

        if (res?.errors && typeof res.errors === "object") {
            const nameMap = {
                receiptono: "ReceiptNo",
                inventoryid: "InventoryName",
                supplierid: "SupplierName",
                documenttypeid: "DocumentTypeName",
                receiptdate: "ReceiptDate",
                description: "Description"
            };

            for (const rawField in res.errors) {
                const messages = res.errors[rawField];
                const message = Array.isArray(messages) ? messages[0] : messages;

                // پاک کردن پیشوند "$."
                let field = rawField.replace(/^\$\./, "");

                // بررسی جزئیات (ReceiptDetailDtos[0].PropertyName)
                const detailMatch = field.match(/^ReceiptDetailDtos\\[(\d+)\\]\.(.+)$/i);
                if (detailMatch) {
                    const index = parseInt(detailMatch[1], 10);
                    const prop = detailMatch[2].toLowerCase();
                    const row = $("#tblReceiptDetails tbody tr").eq(index);

                    let colIndex = null;
                    if (prop.includes("item")) colIndex = 0;
                    else if (prop.includes("amount")) colIndex = 1;
                    else if (prop.includes("unit")) colIndex = 2;
                    else if (prop.includes("description")) colIndex = 3;

                    if (colIndex !== null) {
                        const inputEl = row.find("td").eq(colIndex).find(".form-control");
                        inputEl.addClass("is-invalid");
                        if (inputEl.siblings(".invalid-feedback").length === 0) {
                            inputEl.after(`<div class="invalid-feedback">${message}</div>`);
                        } else {
                            inputEl.siblings(".invalid-feedback").text(message);
                        }
                        hasErrors = true;
                    }
                    continue;
                }

                // فیلدهای اصلی
                const mappedName = nameMap[field.toLowerCase()] || field;
                const inputEl = $(`#formReceipt [name='${mappedName}']`);
                if (inputEl.length > 0) {
                    inputEl.addClass("is-invalid");
                    if (inputEl.siblings(".invalid-feedback").length === 0) {
                        inputEl.after(`<div class="invalid-feedback">${message}</div>`);
                    } else {
                        inputEl.siblings(".invalid-feedback").text(message);
                    }
                    hasErrors = true;
                }
            }
        }

        if (!hasErrors) {
            toastr.error(res?.message || "خطا در ذخیره‌سازی");
        }
    }


});