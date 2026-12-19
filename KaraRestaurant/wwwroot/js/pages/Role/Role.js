$(function () {
    // Set Toastr default options for notifications
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Holds all roles and the currently selected roleId
    let allRoles = [];
    let selectedRoleId = null;

    // Initialize page
    init();

    // Main initializer function
    function init() {
        bindEvents();
        loadAllRoles();
    }

    // Bind UI events to their handlers
    function bindEvents() {
        $("#btnAdd").click(onAddRole);
        $("#btnEdit").click(onEditRole);
        $("#btnDelete").click(onDeleteRole);
        $("#confirmDelete").click(onConfirmDelete);
        $("#formRole").submit(onFormSubmit);
        $("#modalRole").on("hidden.bs.modal", () => resetForm(true));
        $("#txtSearch").on("input", onSearchRole);
    }

    // Fetch all roles from the server and render the tree
    function loadAllRoles() {
        $.get("/Api/Role/all")
            .done(res => {
                allRoles = res || [];
                renderRoleTree(allRoles);
                fillParentSelect(allRoles);
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست نقش‌ها"));
    }

    // Render jsTree from roles list
    function renderRoleTree(data) {
        const treeData = data.map(r => ({
            id: r.roleId.toString(),
            parent: (r.parentId == null) ? "#" : r.parentId.toString(),
            text: r.roleName || "(بدون نام)",
            state: { opened: false }
        }));

        $("#roleTree")
            .jstree("destroy") // Clear any old tree
            .jstree({
                core: { data: treeData, check_callback: true },
                plugins: ["search", "wholerow"]
            })
            .on("select_node.jstree", function (e, d) {
                selectedRoleId = +d.node.id;
            });

        selectedRoleId = null;
    }

    // Fill the "ParentId" dropdown with available roles
    function fillParentSelect(list) {
        const sel = $("#ParentId").empty().append('<option value="">بدون والد</option>');
        list.forEach(r => {
            sel.append(`<option value="${r.roleId}">${r.roleName}</option>`);
        });
    }

    // Show modal for adding a new role
    function onAddRole() {
        selectedRoleId = null;
        resetForm(true);
        fillParentSelect(allRoles);
        $("#modalRole .modal-title").text("افزودن نقش");
        $("#modalRole").modal("show");
    }

    // Show modal for editing the selected role
    function onEditRole() {
        if (!selectedRoleId) {
            toastr.warning("ابتدا یک نقش را انتخاب کنید");
            return;
        }
        resetForm(false);
        fillParentSelect(allRoles);
        $.get(`/Api/Role/${selectedRoleId}`)
            .done(r => {
                $("#RoleId").val(r.roleId);
                $("#RoleName").val(r.roleName);
                $("#Description").val(r.description);
                $("#ParentId").val(r.parentId || "");
                $(`input[name=IsManagementRole][value=${r.isManagementRole ? 1 : 0}]`).prop("checked", true);
                $("#modalRole .modal-title").text("ویرایش نقش");
                $("#modalRole").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات نقش"));
    }

    // Open delete confirmation modal
    function onDeleteRole() {
        if (!selectedRoleId) {
            toastr.warning("ابتدا یک نقش را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Execute delete action after confirmation
    function onConfirmDelete() {
        $.ajax({
            url: `/Api/Role/delete/${selectedRoleId}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllRoles();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف"));
    }

    // Handle form submission for Add/Edit role
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const id = $("#RoleId").val().trim();
        const dto = {
            roleName: $("#RoleName").val().trim(),
            description: $("#Description").val().trim(),
            parentId: $("#ParentId").val() ? +$("#ParentId").val() : null,
            isManagementRole: $("input[name=IsManagementRole]:checked").val() == 1
        };

        let url = "/Api/Role/add";
        let method = "POST";
        if (id) {
            dto.roleId = +id;
            url = "/Api/Role/update";
            method = "PUT";
        }

        $.ajax({
            url,
            method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(id ? "ویرایش انجام شد" : "نقش جدید اضافه شد");
                $("#modalRole").modal("hide");
                loadAllRoles();
            })
            .fail(xhr => {
                $("#formRole .form-control").removeClass("is-invalid");
                $("#formRole .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formRole [name]").each(function () {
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

    // Search roles in the jsTree
    function onSearchRole() {
        const q = $(this).val().trim();
        $("#roleTree").jstree(true).search(q);
    }

    // Reset form values and validation state
    function resetForm(clearValidation) {
        const form = $("#formRole")[0];
        form.reset();
        if (clearValidation) form.classList.remove("was-validated");
        $("#RoleId").val("");
        $("#ParentId").val("");
    }
});
