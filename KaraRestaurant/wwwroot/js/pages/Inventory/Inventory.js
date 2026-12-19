$(function () {
    // === Toastr configuration for notification position and styling ===
    toastr.options = { positionClass: "toast-bottom-left", progressBar: true };

    // === State variables for all inventories and selected inventory id ===
    let allInventories = [];
    let selectedInventoryId = null;

    // === Initialize event bindings and initial data load ===
    init();

    function init() {
        bindEvents();
        loadAllInventories();
        loadAllOrganizations();
    }

    // === Bind all UI button events to their handlers ===
    function bindEvents() {
        $("#btnAdd").click(onAddInventory);
        $("#btnEdit").click(onEditInventory);
        $("#btnDelete").click(onDeleteInventory);
        $("#confirmDelete").click(onConfirmDelete);
        $("#formInventory").submit(onFormSubmit);
        $("#modalInventory").on("hidden.bs.modal", () => resetForm(true));
        $("#txtSearch").on("input", onSearchInventory);
    }

    // === Fetch all inventories from API and render tree ===
    function loadAllInventories() {
        $.get("/Api/Inventory/all")
            .done(res => {
                allInventories = res || [];
                renderInventoryTree(allInventories);
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست انبارها"));
    }

    // === Fetch all organizations and populate the organization dropdown ===
    function loadAllOrganizations(selectedOrgId) {
        $.get("/Api/Organization/all")
            .done(orgs => {
                const sel = $("#OrganizationId").empty().append('<option value="">-- انتخاب کنید --</option>');
                (orgs || []).forEach(o => {
                    sel.append(`<option value="${o.organizationId}">${o.organizationName}</option>`);
                });
                if (selectedOrgId) { $("#OrganizationId").val(selectedOrgId); }
            })
            .fail(() => toastr.error("خطا در بارگذاری لیست سازمان‌ها"));
    }

    // === Render inventory tree view in jsTree format ===
    function renderInventoryTree(data) {
        const treeData = data.map(inv => ({
            id: inv.inventoryId?.toString() || "",
            parent: inv.parentId == null ? "#" : inv.parentId.toString(),
            text: inv.inventoryName || inv.InventoryName || "(بدون نام)",
            state: { opened: false }
        }));

        $("#inventoryTree")
            .jstree("destroy")
            .jstree({
                core: { data: treeData, check_callback: true },
                plugins: ["search", "wholerow"]
            })
            .on("select_node.jstree", function (e, d) {
                selectedInventoryId = d.node.id;
                $("#SelectedInventoryId").val(selectedInventoryId);
            });

        selectedInventoryId = null;
    }

    // === Render parent inventory selection tree for modal form ===
    function renderParentTree(data, selectedParentId) {
        const treeData = data.map(inv => ({
            id: inv.inventoryId?.toString() || "",
            parent: inv.parentId == null ? "#" : inv.parentId.toString(),
            text: inv.inventoryName || inv.InventoryName || "(بدون نام)",
            state: { opened: true }
        }));

        $("#ParentIdTree")
            .jstree("destroy")
            .jstree({
                core: { data: treeData, check_callback: true },
                plugins: ["wholerow"]
            })
            .on("select_node.jstree", function (e, d) {
                $("#ParentId").val(d.node.id);
            });

        if (selectedParentId) {
            $("#ParentIdTree").on("loaded.jstree", function () {
                $("#ParentIdTree").jstree("select_node", selectedParentId.toString());
            });
        }
    }

    // === Open modal in "Add Inventory" mode ===
    function onAddInventory() {
        selectedInventoryId = null;
        resetForm(true);
        loadAllOrganizations();
        renderParentTree(allInventories, null);
        $("#modalInventory .modal-title").text("افزودن انبار");
        $("#modalInventory").modal("show");
    }

    // === Open modal in "Edit Inventory" mode with pre-filled data ===
    function onEditInventory() {
        if (!selectedInventoryId) {
            toastr.warning("ابتدا یک انبار را انتخاب کنید");
            return;
        }
        resetForm(false);

        $.get(`/Api/Inventory/${selectedInventoryId}`)
            .done(inv => {
                $("#InventoryId").val(inv.inventoryId);
                $("#InventoryName").val(inv.inventoryName || inv.InventoryName);
                loadAllOrganizations(inv.organizationId || inv.OrganizationId);
                renderParentTree(allInventories, inv.parentId || inv.ParentId);
                $("#ParentId").val(inv.parentId || inv.ParentId || "");

                $(`input[name=IsCentral][value=${inv.isCentral ?? inv.IsCentral}]`).prop("checked", true);
                $(`input[name=IsActive][value=${inv.isActive ?? inv.IsActive}]`).prop("checked", true);

                $("#modalInventory .modal-title").text("ویرایش انبار");
                $("#modalInventory").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات انبار"));
    }

    // === Show delete confirmation modal ===
    function onDeleteInventory() {
        if (!selectedInventoryId) {
            toastr.warning("ابتدا یک انبار را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // === Send delete request to API ===
    function onConfirmDelete() {
        $.ajax({
            url: `/Api/Inventory/delete/${selectedInventoryId}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllInventories();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف"));
    }

    // === Handle add/edit form submission ===
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const id = $("#InventoryId").val().trim();
        const dto = {
            inventoryName: $("#InventoryName").val().trim(),
            organizationId: $("#OrganizationId").val() || null,
            parentId: $("#ParentId").val() || null,
            isCentral: $("input[name=IsCentral]:checked").val() === "true",
            isActive: $("input[name=IsActive]:checked").val() === "true"
        };

        let url = "/Api/Inventory/add";
        let method = "POST";
        if (id) {
            dto.inventoryId = id;
            url = "/Api/Inventory/update";
            method = "PUT";
        }

        $.ajax({
            url,
            method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(id ? "ویرایش انجام شد" : "انبار جدید اضافه شد");
                $("#modalInventory").modal("hide");
                loadAllInventories();
            })
            .fail(xhr => {
                $("#formInventory .form-control").removeClass("is-invalid");
                $("#formInventory .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formInventory [name]").each(function () {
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

    // === Handle search input for inventory tree ===
    function onSearchInventory() {
        const q = $(this).val().trim();
        $("#inventoryTree").jstree(true).search(q);
    }

    // === Reset form fields and state ===
    function resetForm(clearValidation) {
        const form = $("#formInventory")[0];
        form.reset();
        if (clearValidation) form.classList.remove("was-validated");
        $("#InventoryId").val("");
        $("#ParentId").val("");
        $("#ParentIdTree").jstree("destroy");
        $("#OrganizationId").empty().append('<option value="">-- انتخاب کنید --</option>');
        $("input[name=IsCentral][value=true]").prop("checked", true);
        $("input[name=IsActive][value=true]").prop("checked", true);
    }
});
