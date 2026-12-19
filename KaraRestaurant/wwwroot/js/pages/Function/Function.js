$(function () {
    toastr.options = { positionClass: "toast-bottom-left", progressBar: true };

    let allFunctions = [];
    let selectedFunctionId = null;

    // Initialize functions on page load
    init();

    // Initialization method
    function init() {
        bindEvents();
        loadAllFunctions();
    }

    // Bind event handlers
    function bindEvents() {
        $("#btnAdd").click(onAddFunction);
        $("#btnEdit").click(onEditFunction);
        $("#btnDelete").click(onDeleteFunction);
        $("#confirmDelete").click(onConfirmDeleteFunction);
        $("#formFunction").submit(onFormSubmit);
        $("#modalFunction").on("hidden.bs.modal", () => resetForm(true));
        $("#txtSearch").on("input", onSearchFunction);
    }

    // Fetch and load all functions from API
    function loadAllFunctions() {
        return $.get("/Api/Function/all")
            .done(res => {
                allFunctions = res || [];
                allFunctions.sort((a, b) => (a.order ?? 0) - (b.order ?? 0));
                renderFunctionTree(allFunctions);
                fillParentSelectTree(allFunctions);
            })
            .fail(() => toastr.error("خطا در بارگذاری منوها"));
    }

    // Render the functions tree structure
    function renderFunctionTree(data) {
        const treeData = data.map(item => ({
            id: item.functionId.toString(),
            parent: (item.parentId === null || item.parentId === undefined) ? "#" : item.parentId.toString(),
            text: item.functionTitle || "(بدون عنوان)",
            state: { opened: false },
            order: item.order ?? 0
        }));
        treeData.sort((a, b) => a.order - b.order);

        $("#functionTree").jstree("destroy").jstree({
            core: { data: treeData, check_callback: true },
            plugins: ["search", "wholerow"]
        }).on("select_node.jstree", function (e, d) {
            selectedFunctionId = +d.node.id;
        });

        selectedFunctionId = null;
    }

    // Populate parent select dropdown as a tree
    function fillParentSelectTree(data) {
        const treeData = data.map(f => ({
            id: f.functionId.toString(),
            parent: (f.parentId === null || f.parentId === undefined) ? "#" : f.parentId.toString(),
            text: f.functionTitle || "(بدون عنوان)",
            order: f.order ?? 0,
            state: { opened: false }
        }));
        treeData.sort((a, b) => a.order - b.order);

        $("#ParentIdTree").jstree("destroy").jstree({
            core: { data: treeData, themes: { icons: false }, check_callback: true },
            plugins: ["wholerow"]
        }).on("select_node.jstree", function (e, data) {
            $("#ParentId").val(data.node.id);
        });
    }

    // Handle add function button click
    function onAddFunction() {
        selectedFunctionId = null;
        resetForm(true);
        $("#modalFunction .modal-title").text("افزودن منو");
        $("#IsMenu").prop("checked", true);
        $("#modalFunction").modal("show");
    }

    // Handle edit function button click
    function onEditFunction() {
        if (!selectedFunctionId) {
            toastr.warning("ابتدا یک منو را انتخاب کنید");
            return;
        }
        resetForm(false);
        $.get(`/Api/Function/${selectedFunctionId}`)
            .done(f => {
                $("#FunctionId").val(f.functionId);
                $("#ParentId").val(f.parentId || "");
                $("#FunctionTitle").val(f.functionTitle || "");
                $("#Href").val(f.href || "");
                $("#Icon").val(f.icon || "");
                $("#Order").val(f.order || 0);
                $("#Level").val(f.level || "");
                $(`input[name=IsActive][value=${f.isActive ? "true" : "false"}]`).prop("checked", true);
                $("#IsMenu").prop("checked", f.isMenu);
                $("#modalFunction .modal-title").text("ویرایش منو");
                $("#modalFunction").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات منو"));
    }

    // Handle delete function button click
    function onDeleteFunction() {
        if (!selectedFunctionId) {
            toastr.warning("ابتدا یک منو را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm delete function action
    function onConfirmDeleteFunction() {
        $.ajax({
            url: `/Api/Function/delete/${selectedFunctionId}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllFunctions();
            })
            .fail(() => toastr.error("خطا در حذف منو"));
    }

    // Handle form submit for add/update
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const id = $("#FunctionId").val().trim();
        const dto = {
            parentId: $("#ParentId").val() || null,
            functionTitle: $("#FunctionTitle").val().trim(),
            href: $("#Href").val().trim(),
            icon: $("#Icon").val().trim(),
            order: parseInt($("#Order").val()) || 0,
            level: $("#Level").val() ? parseInt($("#Level").val()) : null,
            isActive: $("input[name=IsActive]:checked").val() === "true",
            isMenu: $("#IsMenu").is(":checked")
        };

        let url = "/Api/Function/add";
        let method = "POST";
        if (id) {
            dto.functionId = id;
            url = "/Api/Function/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(id ? "ویرایش انجام شد" : "منو اضافه شد");
                $("#modalFunction").modal("hide");
                loadAllFunctions();
            })
            .fail(xhr => {
                $("#formFunction .form-control").removeClass("is-invalid");
                $("#formFunction .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formFunction [name]").each(function () {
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

    // Search function in tree
    function onSearchFunction() {
        const q = $(this).val().trim();
        $("#functionTree").jstree(true).search(q);
    }

    // Reset form to default state
    function resetForm(clearValidation) {
        const form = $("#formFunction")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#FunctionId").val("");
        $("#ParentId").val("");
        $("#IsMenu").prop("checked", true);
    }
});
