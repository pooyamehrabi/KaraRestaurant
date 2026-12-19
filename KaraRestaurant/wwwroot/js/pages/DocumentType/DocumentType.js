$(function () {
    // Configure toastr notifications
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Store all documents in memory
    let allDocumentTypes = [];

    // Initialize module
    init();

    function init() {
        bindEvents();
        loadAllDocumentTypes();
    }

    // Bind UI events
    function bindEvents() {
        $("#btnAdd").click(onAddDocumentType);
        $("#btnEdit").click(onEditDocumentType);
        $("#btnDelete").click(onDeleteDocumentType);
        $("#confirmDelete").click(onConfirmDeleteDocumentType);
        $("#formDocumentType").submit(onFormSubmit);
        $("#modalDocumentType").on("hidden.bs.modal", () => resetForm(true));
        $("#tblDocumentType tbody").on("click", "tr", onRowClick);
        $("#txtSearch").on("input", onSearchDocumentType);
    }

    // Load all documents from API
    function loadAllDocumentTypes() {
        return $.get("/Api/DocumentType/all")
            .done(res => {
                allDocumentTypes = res || [];
                renderDocumentTypeTable(allDocumentTypes);
            })
            .fail(() => toastr.error("خطا در بارگذاری سندها"));
    }

    // Render documents table
    function renderDocumentTypeTable(data) {
        const tbody = $("#tblDocumentType tbody").empty();
        data.forEach((d, idx) => {
            $("<tr>")
                .attr("data-idx", idx)
                .append(`<td>${d.documentTypeName || ""}</td>`)
                .appendTo(tbody);
        });
        resetSelection();
    }

    // Handle table row click
    function onRowClick() {
        $("#tblDocumentType tbody tr").removeClass("selected-row");
        $(this).addClass("selected-row");
        const idx = +$(this).attr("data-idx");
        const doc = allDocumentTypes[idx];
        $("#SelectedDocumentTypeId").val(doc.documentTypeId);
    }

    // Clear row selection
    function resetSelection() {
        $("#tblDocumentType tbody tr").removeClass("selected-row");
        $("#SelectedDocumentTypeId").val("");
    }

    // Show modal for adding document
    function onAddDocumentType() {
        $("#SelectedDocumentTypeId").val("");
        resetForm(true);
        $("#modalDocumentType .modal-title").text("افزودن سند");
        $("#modalDocumentType").modal("show");
    }

    // Show modal for editing document
    function onEditDocumentType() {
        const id = $("#SelectedDocumentTypeId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        resetForm(false);
        $.get(`/Api/DocumentType/${id}`)
            .done(d => {
                $("#DocumentTypeId").val(d.documentTypeId || "");
                $("#DocumentTypeName").val(d.documentTypeName || "");
                $("#modalDocumentType .modal-title").text("ویرایش سند");
                $("#modalDocumentType").modal("show");
            })
            .fail(() => toastr.error("خطا در دریافت اطلاعات سند"));
    }

    // Show delete confirmation modal
    function onDeleteDocumentType() {
        const id = $("#SelectedDocumentTypeId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm document deletion
    function onConfirmDeleteDocumentType() {
        const id = $("#SelectedDocumentTypeId").val();
        $.ajax({
            url: `/Api/DocumentType/delete/${id}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllDocumentTypes();
            })
            .fail(xhr => toastr.error(xhr.responseJSON?.message || "خطا در حذف سند"));
    }

    // Handle form submission for add/update
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const documentTypeId = $("#DocumentTypeId").val().trim();
        const dto = {
            documentTypeId: documentTypeId || 0,
            documentTypeName: $("#DocumentTypeName").val().trim()
        };

        let url = "/Api/DocumentType/add";
        let method = "POST";
        if (documentTypeId) {
            url = "/Api/DocumentType/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(documentTypeId ? "ویرایش انجام شد" : "سند اضافه شد");
                $("#modalDocumentType").modal("hide");
                loadAllDocumentTypes();
            })
            .fail(xhr => {
                $("#formDocumentType .form-control").removeClass("is-invalid");
                $("#formDocumentType .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formDocumentType [name]").each(function () {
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

    // Search documents by name
    function onSearchDocumentType() {
        const q = $(this).val().trim().toLowerCase();
        const filtered = q
            ? allDocumentTypes.filter(d =>
                `${d.documentTypeName}`.toLowerCase().includes(q)
            )
            : allDocumentTypes;
        renderDocumentTypeTable(filtered);
    }

    // Reset form fields & validation
    function resetForm(clearValidation) {
        const form = $("#formDocumentType")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#DocumentTypeId").val("");
    }
});
