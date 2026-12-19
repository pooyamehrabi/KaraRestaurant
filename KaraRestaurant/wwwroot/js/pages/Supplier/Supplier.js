$(function () {
    // Toast configuration
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Data storage
    let allSuppliers = [];

    // Initialize module
    init();

    function init() {
        bindEvents();
        loadAllSuppliers();
    }

    // Bind UI events
    function bindEvents() {
        $("#btnAdd").click(onAddSupplier);
        $("#btnEdit").click(onEditSupplier);
        $("#btnDelete").click(onDeleteSupplier);
        $("#confirmDelete").click(onConfirmDeleteSupplier);
        $("#formSupplier").submit(onFormSubmit);
        $("#modalSupplier").on("hidden.bs.modal", () => resetForm(true));
        $("#tblSupplier tbody").on("click", "tr", onRowClick);
        $("#txtSearch").on("input", onSearchSupplier);
    }

    // Load supplier data from server
    function loadAllSuppliers() {
        return $.get("/Api/Supplier/all")
            .done(res => {
                allSuppliers = res || [];
                renderSupplierTable(allSuppliers);
            })
            .fail(() => toastr.error("خطا در بارگذاری تامین‌کنندگان"));
    }

    // Render supplier table
    function renderSupplierTable(data) {
        const tbody = $("#tblSupplier tbody").empty();
        data.forEach((s, idx) => {
            $("<tr>")
                .attr("data-idx", idx)
                .append(`<td>${s.supplierName || ""}</td>`)
                .append(`<td>${s.contactPerson || ""}</td>`)
                .append(`<td>${s.phoneNo || ""}</td>`)
                .append(`<td>${s.email || ""}</td>`)
                .append(`<td>${s.address || ""}</td>`)
                .appendTo(tbody);
        });
        resetSelection();
    }

    // Handle row click selection
    function onRowClick() {
        $("#tblSupplier tbody tr").removeClass("selected-row");
        $(this).addClass("selected-row");
        const idx = +$(this).attr("data-idx");
        const supplier = allSuppliers[idx];
        $("#SelectedSupplierId").val(supplier.supplierId);
    }

    // Clear row selection
    function resetSelection() {
        $("#tblSupplier tbody tr").removeClass("selected-row");
        $("#SelectedSupplierId").val("");
    }

    // Open modal for adding a supplier
    function onAddSupplier() {
        $("#SelectedSupplierId").val("");
        resetForm(true);
        $("#modalSupplier .modal-title").text("افزودن تامین‌کننده");
        $("#modalSupplier").modal("show");
    }

    // Open modal for editing a supplier
    function onEditSupplier() {
        const id = $("#SelectedSupplierId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        resetForm(false);
        $.get(`/Api/Supplier/${id}`)
            .done(s => {
                $("#SupplierId").val(s.supplierId || "");
                $("#SupplierName").val(s.supplierName || "");
                $("#ContactPerson").val(s.contactPerson || "");
                $("#PhoneNo").val(s.phoneNo || "");
                $("#Email").val(s.email || "");
                $("#Address").val(s.address || "");
                $("#modalSupplier .modal-title").text("ویرایش تامین‌کننده");
                $("#modalSupplier").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات تامین‌کننده"));
    }

    // Show delete confirmation modal
    function onDeleteSupplier() {
        const id = $("#SelectedSupplierId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Delete supplier from server
    function onConfirmDeleteSupplier() {
        const id = $("#SelectedSupplierId").val();
        $.ajax({
            url: `/Api/Supplier/delete/${id}`,
            method: "DELETE"
        })
            .done(res => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllSuppliers();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف تامین‌کننده"));
    }

    // Add or update supplier
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const supplierId = $("#SupplierId").val().trim();
        const dto = {
            supplierId: supplierId || 0,
            supplierName: $("#SupplierName").val().trim(),
            contactPerson: $("#ContactPerson").val().trim(),
            phoneNo: $("#PhoneNo").val().trim(),
            email: $("#Email").val().trim(),
            address: $("#Address").val().trim()
        };

        let url = "/Api/Supplier/add";
        let method = "POST";
        if (supplierId) {
            url = "/Api/Supplier/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(supplierId ? "ویرایش انجام شد" : "تامین‌کننده اضافه شد");
                $("#modalSupplier").modal("hide");
                loadAllSuppliers();
            })
            .fail(xhr => {
                $("#formSupplier .form-control").removeClass("is-invalid");
                $("#formSupplier .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formSupplier [name]").each(function () {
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

    // Search in supplier list
    function onSearchSupplier() {
        const q = $(this).val().trim().toLowerCase();
        const filtered = q
            ? allSuppliers.filter(s =>
                `${s.supplierName} ${s.contactPerson} ${s.phoneNo} ${s.email} ${s.address}`.toLowerCase().includes(q)
            )
            : allSuppliers;
        renderSupplierTable(filtered);
    }

    // Reset form fields and validation
    function resetForm(clearValidation) {
        const form = $("#formSupplier")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#SupplierId").val("");
    }
});
