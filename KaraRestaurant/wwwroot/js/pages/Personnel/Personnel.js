$(document).ready(function () {
    // Toast config
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    let allPeople = [];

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
        ["#BirthDate", "#EmploymentDate", "#ReleaseDate"].forEach(sel => {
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

    // --- load initial data ---
    initDatePickers();
    loadTable();
    loadOrganizations();

    // --- modal cleanup ---
    $("#modalPerson").on("hidden.bs.modal", function () {
        resetForm();
        resetValidation();
    });

    // --- Add / Edit / Delete buttons ---
    $("#btnAdd").click(function () {
        resetForm();
        resetValidation();
        $("#tblPeople tr").removeClass("selected-row");
        $("#SelectedPersonId").val("");
        $("#modalPerson .modal-title").text("افزودن پرسنل");
        $("#modalPerson").modal("show");
    });

    $("#btnEdit").click(function () {
        const id = $("#SelectedPersonId").val();
        if (!id) {
            toastr.warning("لطفاً یک ردیف را انتخاب کنید.");
            return;
        }
        resetValidation();
        fillForm(id, () => {
            $("#modalPerson .modal-title").text("ویرایش پرسنل");
            $("#modalPerson").modal("show");
        });
    });

    $("#btnDelete").click(function () {
        const id = $("#SelectedPersonId").val();
        if (!id) {
            toastr.warning("لطفاً یک ردیف را انتخاب کنید.");
            return;
        }
        $("#modalDelete").modal("show");
    });

    $("#confirmDelete").click(function () {
        const id = $("#SelectedPersonId").val();
        $.ajax({
            url: `/api/Person/delete/${id}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadTable();
            })
            .fail(xhr => {
                toastr.error(xhr.responseJSON?.message || "خطا در حذف");
            });
    });

    // --- form submit (add / update) ---
    $("#formPerson").submit(function (e) {
        e.preventDefault();
        const form = this;
        form.classList.add("was-validated");
        resetValidation(); // clear old field errors

        const selectedId = $("#SelectedPersonId").val();
        const isEdit = !!selectedId;

        // build DTO
        const dto = {
            PersonName: $("#PersonName").val().trim(),
            PersonFamily: $("#PersonFamily").val().trim(),
            FatherName: $("#FatherName").val().trim() || null,
            NationalCode: $("#NationalCode").val().trim(),
            BirthDate: farsiToEnglishDigits($("#BirthDate").val().trim()) || null,
            Gender: $("input[name=Gender]:checked").val() === "1",
            BirthPlace: $("#BirthPlace").val().trim() || null,
            PhoneNo: $("#PhoneNo").val().trim() || null,
            Email: $("#Email").val().trim() || null,
            CardNo: $("#CardNo").val().trim(),
            PersonnelCode: $("#PersonnelCode").val().trim(),
            IsActive: $("input[name=IsActive]:checked").val() === "1",
            OrganizationId: parseInt($("#OrganizationId").val(), 10) || null,
            EmploymentDate: farsiToEnglishDigits($("#EmploymentDate").val().trim()) || null,
            ReleaseDate: farsiToEnglishDigits($("#ReleaseDate").val().trim()) || null,
            PersonType: $("#PersonType").val().trim() || null,
            ReservationNeed: $("input[name=ReservationNeed]:checked").val() === "1",
            MaxGetFood: +$("#MaxGetFood").val() || 0
        };

        if (isEdit) {
            dto.PersonId = selectedId;
            dto.Balance = +$("#Balance").val() || 0;
        }

        const url = isEdit ? "/api/Person/update" : "/api/Person/add";
        const method = isEdit ? "PUT" : "POST";

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done((res) => {
                const serverMessage = res?.message || (isEdit
                    ? "ویرایش با موفقیت انجام شد"
                    : "افزودن با موفقیت انجام شد");

                toastr.success(serverMessage);
                $("#modalPerson").modal("hide");
                loadTable();
            })
            .fail(xhr => {
                $("#formPerson .form-control").removeClass("is-invalid");
                $("#formPerson .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formPerson [name]").each(function () {
                        nameLookup[$(this).attr("name").toLowerCase()] = $(this);
                    });

                    for (const fieldName in errorDict) {
                        const cleanFieldName = fieldName.replace(/^\$\./, "").toLowerCase();
                        const errorMessages = errorDict[fieldName];

                        const field = nameLookup[cleanFieldName];
                        if (field) {
                            hasFieldErrors = true;
                            field.addClass("is-invalid");
                            field.siblings(".invalid-feedback").text(errorMessages[0]);
                        }
                    }
                }

                if (!hasFieldErrors) {
                    toastr.error(xhr.responseJSON?.message || "خطا در ذخیره‌سازی");
                }
            });
    });

    // --- search filter ---
    $("#txtSearch").on("input", function () {
        const q = $(this).val().trim().toLowerCase();
        if (!q) return renderTable(allPeople);

        const filtered = allPeople.filter(p => {
            const hay = `${p.personName} ${p.personFamily} ${p.nationalCode} ${p.personnelCode}`.toLowerCase();
            return hay.includes(q);
        });
        renderTable(filtered);
    });

    // ------------------------------------------------------
    // helper functions (table / API)
    // ------------------------------------------------------
    function loadTable() {
        $.get("/api/Person/accessible")
            .done(res => {
                allPeople = res || [];
                renderTable(allPeople);
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست پرسنل"));
    }

    function renderTable(data) {
        const tbody = $("#tblPeople tbody").empty();
        data.forEach(p => {
            const tr = $("<tr>")
                .append(`<td>${p.personName || ""}</td>`)
                .append(`<td>${p.personFamily || ""}</td>`)
                .append(`<td>${p.fatherName || ""}</td>`)
                .append(`<td>${p.nationalCode || ""}</td>`)
                .append(`<td>${isoToPersian(p.birthDate)}</td>`)
                .append(`<td>${p.gender ? "مرد" : "زن"}</td>`)
                .append(`<td>${p.birthPlace || ""}</td>`)
                .append(`<td>${p.phoneNo || ""}</td>`)
                .append(`<td>${p.email || ""}</td>`)
                .append(`<td>${p.cardNo || ""}</td>`)
                .append(`<td>${p.personnelCode || ""}</td>`)
                .append(`<td>${p.isActive ? "فعال" : "غیرفعال"}</td>`)
                .append(`<td>${p.organizationName || ""}</td>`)
                .append(`<td>${isoToPersian(p.employmentDate)}</td>`)
                .append(`<td>${isoToPersian(p.releaseDate)}</td>`)
                .append(`<td>${p.personType || ""}</td>`)
                .append(`<td>${p.reservationNeed ? "بله" : "خیر"}</td>`)
                .append(`<td>${p.maxGetFood}</td>`)
                .append(`<td>${p.balance ?? ""}</td>`)
                .click(function () {
                    $("#tblPeople tr").removeClass("selected-row");
                    $(this).addClass("selected-row");

                    if (!$("#SelectedPersonId").length) {
                        $("body").append('<input type="hidden" id="SelectedPersonId" />');
                    }
                    $("#SelectedPersonId").val(p.personId);
                });
            tbody.append(tr);
        });
    }

    function loadOrganizations() {
        $.get("/api/Organization/all")
            .done(orgs => {
                const sel = $("#OrganizationId").empty()
                    .append('<option value="">-- انتخاب کنید --</option>');
                orgs.forEach(o =>
                    sel.append(`<option value="${o.organizationId}">${o.organizationName}</option>`)
                );
            })
            .fail(() => toastr.error("خطا در بارگذاری سازمان‌ها"));
    }

    function fillForm(id, cb) {
        $.get(`/api/Person/${id}`)
            .done(p => {
                // basic
                $("#PersonName").val(p.personName);
                $("#PersonFamily").val(p.personFamily);
                $("#FatherName").val(p.fatherName);
                $("#NationalCode").val(p.nationalCode);
                // extra
                $("#BirthPlace").val(p.birthPlace);
                $("#PhoneNo").val(p.phoneNo);
                $("#Email").val(p.email);
                // attendance
                $("#CardNo").val(p.cardNo);
                $("#PersonnelCode").val(p.personnelCode);
                // employment
                $("#OrganizationId").val(p.organizationId);
                $("#PersonType").val(p.personType);
                $("#MaxGetFood").val(p.maxGetFood);
                $("#Balance").val(p.balance);

                $(`input[name=Gender][value=${p.gender ? 1 : 0}]`).prop("checked", true);
                $(`input[name=IsActive][value=${p.isActive ? 1 : 0}]`).prop("checked", true);
                $(`input[name=ReservationNeed][value=${p.reservationNeed ? 1 : 0}]`).prop("checked", true);

                // --- تاریخ تولد ---
                if (p.birthDate && !p.birthDate.startsWith("0001-01-01")) {
                    const bdArray = isoToPersianArray(p.birthDate);
                    const bdFarsi = isoToPersian(p.birthDate);
                    safeSetDate("#BirthDate", bdArray, bdFarsi);
                } else {
                    safeClearDate("#BirthDate");
                }

                // --- تاریخ استخدام ---
                if (p.employmentDate && !p.employmentDate.startsWith("0001-01-01")) {
                    const edArray = isoToPersianArray(p.employmentDate);
                    const edFarsi = isoToPersian(p.employmentDate);
                    safeSetDate("#EmploymentDate", edArray, edFarsi);
                } else {
                    safeClearDate("#EmploymentDate");
                }

                // --- تاریخ ترک خدمت ---
                if (p.releaseDate && !p.releaseDate.startsWith("0001-01-01")) {
                    const rdArray = isoToPersianArray(p.releaseDate);
                    const rdFarsi = isoToPersian(p.releaseDate);
                    safeSetDate("#ReleaseDate", rdArray, rdFarsi);
                } else {
                    safeClearDate("#ReleaseDate");
                }

                cb?.();
            })
            .fail(xhr => {
                if (xhr.responseJSON && xhr.responseJSON.message) {
                    toastr.warning(xhr.responseJSON.message);
                } else {
                    toastr.error("خطا در دریافت اطلاعات");
                }
            });

    }

    function resetForm() {
        $("#formPerson")[0].reset();
        $("#Balance").val("");
        $("#BirthDate, #EmploymentDate, #ReleaseDate").val("");

        // از توابع ایمن استفاده کن
        safeClearDate("#BirthDate");
        safeClearDate("#EmploymentDate");
        safeClearDate("#ReleaseDate");
    }

    function resetValidation() {
        const formEl = $("#formPerson")[0];
        formEl.classList.remove("was-validated");
        $("#formPerson .form-control, #formPerson .form-check-input")
            .removeClass("is-invalid is-valid");
        $("#formPerson .invalid-feedback").text("");
    }

    // --- date conversion utilities ---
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
});
