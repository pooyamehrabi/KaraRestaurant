$(function () {
    // Configure toastr notifications
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Store all restaurants and selected ID
    let allRestaurants = [];
    let selectedRestaurantId = null;

    // Entry point
    init();

    // Initialize events and load data
    function init() {
        bindEvents();
        loadAllRestaurants();
    }

    // Bind UI events
    function bindEvents() {
        $("#btnAdd").click(onAddRestaurant);
        $("#btnEdit").click(onEditRestaurant);
        $("#btnDelete").click(onDeleteRestaurant);
        $("#confirmDelete").click(onConfirmDelete);
        $("#formRestaurant").submit(onFormSubmit);
        $("#modalRestaurant").on("hidden.bs.modal", () => resetForm(true));
        $("#txtSearch").on("input", onSearchRestaurant);
        $("#tblRestaurant tbody").on("click", "tr", onSelectTableRow);
    }

    // Load all restaurants from API
    function loadAllRestaurants() {
        $.get("/api/restaurant/all")
            .done(res => {
                allRestaurants = res || [];
                renderRestaurantTable(allRestaurants);
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست رستوران‌ها"));
    }

    // Render restaurant table
    function renderRestaurantTable(data) {
        const tbody = $("#tblRestaurant tbody").empty();
        data.forEach(r => {
            const tr = $(`
                <tr data-id="${r.restaurantId}">
                    <td>${r.restaurantName || ""}</td>
                    <td>${r.address || ""}</td>
                    <td>${r.phoneNo || ""}</td>
                    <td>${r.organizationName || ""}</td>
                    <td>${r.isActive ? "فعال" : "غیرفعال"}</td>
                </tr>
            `);
            tbody.append(tr);
        });
        selectedRestaurantId = null;
    }

    // Handle row selection
    function onSelectTableRow() {
        $("#tblRestaurant tbody tr").removeClass("table-active");
        $(this).addClass("table-active");
        selectedRestaurantId = $(this).data("id");
    }

    // Add new restaurant modal
    function onAddRestaurant() {
        selectedRestaurantId = null;
        resetForm(true);
        fillOrganizationSelect();
        $("#modalRestaurant .modal-title").text("افزودن رستوران");
        $("#modalRestaurant").modal("show");
    }

    // Edit restaurant modal
    function onEditRestaurant() {
        if (!selectedRestaurantId) {
            toastr.warning("ابتدا یک رستوران را انتخاب کنید");
            return;
        }
        resetForm(false);
        fillOrganizationSelect();
        $.get(`/api/restaurant/${selectedRestaurantId}`)
            .done(r => {
                $("#RestaurantId").val(r.restaurantId);
                $("#RestaurantName").val(r.restaurantName);
                $("#Address").val(r.address || "");
                $("#PhoneNo").val(r.phoneNo || "");
                $("#OrganizationId").val(r.organizationId || "");
                $(`input[name=IsActive][value=${r.isActive ? 1 : 0}]`).prop("checked", true);
                $("#modalRestaurant .modal-title").text("ویرایش رستوران");
                $("#modalRestaurant").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات رستوران"));
    }

    // Open delete confirmation modal
    function onDeleteRestaurant() {
        if (!selectedRestaurantId) {
            toastr.warning("ابتدا یک رستوران را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm and execute delete
    function onConfirmDelete() {
        console.log("Deleting ID:", selectedRestaurantId, typeof selectedRestaurantId);
        $.ajax({
            url: `/api/restaurant/delete/${selectedRestaurantId}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllRestaurants();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف"));
    }

    // Handle form submit (add or update)
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const id = $("#RestaurantId").val().trim();
        const dto = {
            restaurantName: $("#RestaurantName").val().trim(),
            address: $("#Address").val().trim(),
            phoneNo: $("#PhoneNo").val().trim(),
            organizationId: $("#OrganizationId").val() ? parseInt($("#OrganizationId").val(), 10) : 0,
            isActive: $("input[name=IsActive]:checked").val() == 1
        };

        let url = "/api/restaurant/add";
        let method = "POST";
        if (id) {
            dto.restaurantId = id;
            url = "/api/restaurant/update";
            method = "PUT";
        }

        $.ajax({
            url,
            method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(id ? "ویرایش انجام شد" : "رستوران جدید اضافه شد");
                $("#modalRestaurant").modal("hide");
                loadAllRestaurants();
            })
            .fail(xhr => {
                $("#formRestaurant .form-control").removeClass("is-invalid");
                $("#formRestaurant .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formRestaurant [name]").each(function () {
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

    // Search in table rows
    function onSearchRestaurant() {
        const q = $(this).val().trim().toLowerCase();
        $("#tblRestaurant tbody tr").each(function () {
            const rowText = $(this).text().toLowerCase();
            $(this).toggle(rowText.includes(q));
        });
    }

    // Populate organization dropdown
    function fillOrganizationSelect() {
        $.get("/api/organization/all")
            .done(list => {
                const sel = $("#OrganizationId").empty().append('<option value="">-- انتخاب کنید --</option>');
                list.forEach(o => {
                    sel.append(`<option value="${o.organizationId}">${o.organizationName}</option>`);
                });
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست سازمان‌ها"));
    }

    // Reset form inputs
    function resetForm(clearValidation) {
        const form = $("#formRestaurant")[0];
        form.reset();
        if (clearValidation) form.classList.remove("was-validated");
        $("#RestaurantId").val("");
        $("#OrganizationId").val("");
    }
});
