$(function () {
	// Configure toastr notification
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Global state arrays and selected person
    let allOrganization = [];
    let selectedOrganization = null;

    // Initialize module
    init();

    // Initialization function
    function init() {
        bindEvents();
        loadallOrganization();
    }

    // Bind all UI event handlers
    function bindEvents() {
        // Organization CRUD buttons
        $("#btnAdd").click(onAddOrganization);
        $("#btnEdit").click(onEditOrganization);
        $("#btnDelete").click(onDeleteOrganization);
        $("#confirmDelete").click(onConfirmDeleteOrganization);

        // Organization form submit
        $("#formOrganization").submit(onFormSubmit);
        $("#modalOrganization").on("hidden.bs.modal", () => resetForm(true));

        // Table row selection
        $("#tblOrganization tbody").on("click", "tr", onRowClick);

        // Organization search
        $("#txtSearch").on("input", onSearchOrganization);
    }

    // Get all Organizations from backend
    function loadallOrganization() {
        return $.get("/Api/Organization/all")
            .done(res => {
                allOrganization = res || [];
                renderOrganizationTable(allOrganization);
            })
            .fail(() => toastr.error("خطا در بارگذاری سازمان ها"));
    }

    // Render Organization table
    function renderOrganizationTable(data) {
        const tbody = $("#tblOrganization tbody").empty();
        data.forEach((o) => {
            $("<tr>")
                .data("id", o.organizationId)
                .append(`<td>${o.organizationName || ""}</td>`)
                .append(`<td>${o.address || ""}</td>`)
                .append(`<td>${o.phoneNo || ""}</td>`)
                .append(`<td>${o.email || ""}</td>`)
                .append(`<td>${o.isActive ? "فعال" : "غیرفعال"}</td>`)
                .appendTo(tbody);
        });
        resetSelection();
    }

    // Handle row selection
    function onRowClick() {
        $("#tblOrganization tbody tr").removeClass("selected-row");
        $(this).addClass("selected-row");
        if (!$("#SelectedOrganizationId").length) {
            $("body").append('<input type="hidden" id="SelectedOrganizationId">');
        }
        const id = $(this).data("id");
        $("#SelectedOrganizationId").val(id);
    }

    // Clear selected rows
    function resetSelection() {
        $("#tblOrganization tbody tr").removeClass("selected-row");
        $("#SelectedOrganizationId").val("");
    }

    // Open add Organization modal
    function onAddOrganization() {
        $("#SelectedOrganizationId").val("");
        resetForm(true);
        $("#modalOrganization .modal-title").text("افزودن سازمان");
        $("#modalOrganization").modal("show");
    }

    // Open edit organization modal
    function onEditOrganization() {
        const id = $("#SelectedOrganizationId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        resetForm(false);
        $.get(`/Api/Organization/${id}`)
            .done(u => {
                $("#OrganizationId").val(u.organizationId || "");
                $("#OrganizationName").val(u.organizationName || "");
                $("#Address").val(u.address || "");
                $("#PhoneNo").val(u.phoneNo || "");
                $("#Email").val(u.email || "");
                $(`input[name=IsActive][value=${u.isActive ? 1 : 0}]`).prop("checked", true);
                $("#modalOrganization .modal-title").text("ویرایش سازمان");
                $("#modalOrganization").modal("show");
            })
            .fail(() => {
                toastr.error("خطا در دریافت اطلاعات سازمان");
            });
    }

    // Show delete confirmation modal
    function onDeleteOrganization() {
        const id = $("#SelectedOrganizationId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm organization delete
    function onConfirmDeleteOrganization() {
        const id = $("#SelectedOrganizationId").val();
        $.ajax({
            url: `/Api/Organization/delete/${id}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadallOrganization();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف"));
    }

    // Handle add/edit organization form submit
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const organizationId = $("#OrganizationId").val().trim();
        const dto = {
            organizationName: $("#OrganizationName").val().trim(),
            address: $("#Address").val().trim(),
            phoneNo: $("#PhoneNo").val().trim(),
            email: $("#Email").val().trim(),
            isActive: $("input[name=IsActive]:checked").val() === "1",
        };

        if (organizationId) {
            dto.organizationId = parseInt(organizationId);
        }

        let url = "/Api/Organization/add";
        let method = "POST";
        if (organizationId) {
            url = "/Api/Organization/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(organizationId ? "ویرایش انجام شد" : "سازمان اضافه شد");
                $("#modalOrganization").modal("hide");
                loadallOrganization();
            })
            .fail(xhr => {
                $("#formOrganization .form-control").removeClass("is-invalid");
                $("#formOrganization .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formOrganization [name]").each(function () {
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

    // Search organizations by keyword
    function onSearchOrganization() {
        const q = $(this).val().trim().toLowerCase();
        const filtered = q
            ? allOrganization.filter(u =>
                `${u.organizationName}`.toLowerCase().includes(q)
            )
            : allOrganization;
        renderOrganizationTable(filtered);
    }

    // Reset form fields
    function resetForm(clearValidation) {
        const form = $("#formOrganization")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#OrganizationId").val("");
    }

});