$(function () {
    // Configure toast notifications
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // State variables
    let allItems = [];
    let selectedItem = null;

    // Initialize module
    init();

    function init() {
        bindEvents();
        loadAllItems();
    }

    // Attach UI event handlers
    function bindEvents() {
        $("#btnAdd").click(onAddItem);
        $("#btnEdit").click(onEditItem);
        $("#btnDelete").click(onDeleteItem);
        $("#confirmDelete").click(onConfirmDeleteItem);
        $("#formItem").submit(onFormSubmit);
        $("#modalItem").on("hidden.bs.modal", () => resetForm(true));
        $("#tblItem tbody").on("click", "tr", onRowClick);
        $("#txtSearch").on("input", onSearchItem);
    }

    // Fetch all items from API
    function loadAllItems() {
        return $.get("/Api/Item/all")
            .done(res => {
                allItems = res || [];
                renderItemTable(allItems);
            })
            .fail(() => toastr.error("خطا در بارگذاری کالاها"));
    }

    // Render items in table
    function renderItemTable(data) {
        const tbody = $("#tblItem tbody").empty();
        data.forEach((i, idx) => {
            $("<tr>")
                .attr("data-idx", idx)
                .append(`<td>${i.itemName || ""}</td>`)
                .append(`<td>${i.amount ?? ""}</td>`)
                .append(`<td>${i.unit || ""}</td>`)
                .append(`<td>${i.calories ?? ""}</td>`)
                .append(`<td>${i.description || ""}</td>`)
                .append(`<td>${i.isActive ? "فعال" : "غیرفعال"}</td>`)
                .appendTo(tbody);
        });
        resetSelection();
    }

    // Handle table row selection
    function onRowClick() {
        $("#tblItem tbody tr").removeClass("selected-row");
        $(this).addClass("selected-row");
        const idx = +$(this).attr("data-idx");
        const item = allItems[idx];
        if (!$("#SelectedItemId").length) {
            $("body").append('<input type="hidden" id="SelectedItemId">');
        }
        $("#SelectedItemId").val(item.itemId);
    }

    // Clear row selection
    function resetSelection() {
        $("#tblItem tbody tr").removeClass("selected-row");
        $("#SelectedItemId").val("");
    }

    // Open modal to add item
    function onAddItem() {
        $("#SelectedItemId").val("");
        resetForm(true);
        $("#modalItem .modal-title").text("افزودن کالا");
        $("#modalItem").modal("show");
    }

    // Open modal to edit selected item
    function onEditItem() {
        const id = $("#SelectedItemId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        resetForm(false);
        $.get(`/Api/Item/${id}`)
            .done(i => {
                $("#ItemId").val(i.itemId || "");
                $("#ItemName").val(i.itemName || "");
                $("#Amount").val(i.amount ?? "");
                $("#Unit").val(i.unit || "");
                $("#Calories").val(i.calories ?? "");
                $("#Description").val(i.description || "");
                $(`input[name=IsActive][value=${i.isActive ? "true" : "false"}]`).prop("checked", true);
                $("#modalItem .modal-title").text("ویرایش کالا");
                $("#modalItem").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات کالا"));
    }

    // Show delete confirmation modal
    function onDeleteItem() {
        const id = $("#SelectedItemId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm delete action
    function onConfirmDeleteItem() {
        const id = $("#SelectedItemId").val();
        $.ajax({
            url: `/Api/Item/delete/${id}`,
            method: "DELETE"
        })
            .done(res => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllItems();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف کالا"));
    }

    // Handle form submission (Add/Update)
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const itemId = $("#ItemId").val().trim();
        const dto = {
            itemId: itemId || 0,
            itemName: $("#ItemName").val().trim(),
            amount: parseFloat($("#Amount").val()) || 0,
            unit: $("#Unit").val().trim(),
            calories: parseFloat($("#Calories").val()) || 0,
            description: $("#Description").val().trim(),
            isActive: $("input[name=IsActive]:checked").val() === "true"
        };

        let url = "/Api/Item/add";
        let method = "POST";
        if (itemId) {
            url = "/Api/Item/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(itemId ? "ویرایش انجام شد" : "کالا اضافه شد");
                $("#modalItem").modal("hide");
                loadAllItems();
            })
            .fail(xhr => {
                $("#formItem .form-control").removeClass("is-invalid");
                $("#formItem .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formItem [name]").each(function () {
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
    }

    // Local search filter
    function onSearchItem() {
        const q = $(this).val().trim().toLowerCase();
        const filtered = q
            ? allItems.filter(i =>
                `${i.itemName} ${i.unit} ${i.description || ""}`.toLowerCase().includes(q)
            )
            : allItems;
        renderItemTable(filtered);
    }

    // Reset form fields
    function resetForm(clearValidation) {
        const form = $("#formItem")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#ItemId").val("");
    }
});
