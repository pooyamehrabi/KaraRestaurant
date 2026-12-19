$(function () {
    // Configure toastr notification
    toastr.options = {
        positionClass: "toast-bottom-left",
        progressBar: true
    };

    // Global state arrays and selected person
    let allUsers = [];
    let allPersons = [];
    let selectedPerson = null;

    // Initialize module
    init();

    // Initialization function
    function init() {
        bindEvents();
        loadAllPersons().done(() => {
            loadAllUsers();
        });
    }

    // Bind all UI event handlers
    function bindEvents() {
        // User CRUD buttons
        $("#btnAdd").click(onAddUser);
        $("#btnEdit").click(onEditUser);
        $("#btnDelete").click(onDeleteUser);
        $("#confirmDelete").click(onConfirmDeleteUser);

        // User form submit
        $("#formUser").submit(onFormSubmit);
        $("#modalUser").on("hidden.bs.modal", () => resetForm(true));

        // Table row selection
        $("#tblUser tbody").on("click", "tr", onRowClick);

        // User search
        $("#txtSearch").on("input", onSearchUser);

        // Live search for personnel
        $("#PersonSearch").on("input", onPersonLiveSearch);
        $("#PersonSearchResults").on("click", "a", onPersonSearchSelect);
        $(document).on("click", closePersonSearchResults);

        // Show modal with all personnel
        $("#ShowAllPersons").click(() => {
            selectedPerson = null;
            $("#AllPersonsModal")
                .modal({ backdrop: "static", keyboard: false })
                .modal("show");
        });

        // Select person from the modal table
        $("#AllPersonsTable tbody").on("click", "tr", function () {
            $("#AllPersonsTable tbody tr").removeClass("selected-row");
            $(this).addClass("selected-row");
            selectedPerson = {
                personId: $(this).data("id"),
                personName: $(this).data("name"),
                personFamily: $(this).data("family"),
                cardNo: $(this).data("cardno"),
            };
        });

        // Confirm selected person
        $("#btnSelectPerson").click(() => {
            if (!selectedPerson) {
                toastr.warning("ابتدا یک سطر را انتخاب کنید");
                return;
            }
            const fullName = `${selectedPerson.personName} ${selectedPerson.personFamily || ""}`.trim();
            $("#PersonId").val(selectedPerson.personId);
            $("#PersonSearch").val(fullName);
            $("#UserName").val(selectedPerson.cardNo || "");
            $("#DisplayName").val(fullName);
            $("#AllPersonsModal").modal("hide");
        });

        // Keep parent modal open when child modal closes
        $("#AllPersonsModal").on("hidden.bs.modal", function () {
            if ($(".modal.show").length) {
                $("body").addClass("modal-open");
            }
        });
    }

    // Get all users from backend
    function loadAllUsers() {
        return $.get("/Api/User/accessible")
            .done(res => {
                allUsers = res || [];
                renderUserTable(allUsers);
            })
            .fail(() => toastr.error("خطا در بارگذاری کاربران"));
    }

    // Render user table
    function renderUserTable(data) {
        const tbody = $("#tblUser tbody").empty();
        data.forEach((u, idx) => {
            const person = allPersons.find(p => p.personId === u.personId) || {};
            const personFullName = `${person.personName || ""} ${person.personFamily || ""}`.trim();
            $("<tr>")
                .attr("data-idx", idx)
                .append(`<td>${u.userName || ""}</td>`)
                .append(`<td>${personFullName}</td>`)
                .append(`<td>${u.isActive ? "فعال" : "غیرفعال"}</td>`)
                .append(`<td>${u.displayName || ""}</td>`)
                .appendTo(tbody);
        });
        resetSelection();
    }

    // Handle row selection
    function onRowClick() {
        $("#tblUser tbody tr").removeClass("selected-row");
        $(this).addClass("selected-row");
        const idx = +$(this).attr("data-idx");
        const user = allUsers[idx];
        if (!$("#SelectedUserId").length) {
            $("body").append('<input type="hidden" id="SelectedUserId">');
        }
        $("#SelectedUserId").val(user.userId);
    }

    // Clear selected rows
    function resetSelection() {
        $("#tblUser tbody tr").removeClass("selected-row");
        $("#SelectedUserId").val("");
    }

    // Open add user modal
    function onAddUser() {
        $("#SelectedUserId").val("");
        resetForm(true);
        $("#modalUser .modal-title").text("افزودن کاربر");

        $("#Password").attr("required", true)
            .removeAttr("placeholder");

        $("#modalUser").modal("show");
    }

    // Open edit user modal
    function onEditUser() {
        const id = $("#SelectedUserId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        resetForm(false);

        $("#Password").removeAttr("required");

        $.get(`/Api/User/${id}`)
            .done(u => {
                $("#UserId").val(u.userId || "");
                let person = allPersons.find(p => p.personId === u.personId);
                if (!person && u.personId) {
                    person = {
                        personId: u.personId,
                        personName: u.personName || "",
                        personFamily: u.personFamily || "",
                        cardNo: u.cardNo || ""
                    };
                    allPersons.push(person);
                }
                const fullName = `${person?.personName || ""} ${person?.personFamily || ""}`.trim();
                $("#PersonId").val(person?.personId || "");
                $("#PersonSearch").val(fullName);
                $("#DisplayName").val(u.displayName || fullName);
                $("#CardNo").val(u.cardNo);
                $("#PersonName").val(u.personName);
                $("#PersonFamily").val(u.personFamily);
                $("#UserName").val(u.userName || person?.cardNo || "");
                $(`input[name=IsActive][value=${u.isActive ? 1 : 0}]`).prop("checked", true);

                $("#Password")
                    .attr("placeholder", "در صورتی که نمی خواهید رمز رو تغییر دهید این فیلد را خالی بگذارید");

                $("#modalUser .modal-title").text("ویرایش کاربر");
                $("#modalUser").modal("show");
            })
            .fail(() => {
                toastr.error("خطا در دریافت اطلاعات کاربر");
            });
    }

    // Show delete confirmation modal
    function onDeleteUser() {
        const id = $("#SelectedUserId").val();
        if (!id) {
            toastr.warning("ابتدا یک سطر را انتخاب کنید");
            return;
        }
        $("#modalDelete").modal("show");
    }

    // Confirm user delete
    function onConfirmDeleteUser() {
        const id = $("#SelectedUserId").val();
        $.ajax({
            url: `/Api/User/delete/${id}`,
            method: "DELETE"
        })
            .done(() => {
                toastr.success("حذف با موفقیت انجام شد");
                $("#modalDelete").modal("hide");
                loadAllUsers();
            })
            .fail(() => toastr.error("خطا در حذف"));
    }

    // Handle add/edit user form submit
    function onFormSubmit(e) {
        e.preventDefault();
        const form = e.target;
        form.classList.add("was-validated");

        const userId = $("#UserId").val().trim() || "00000000-0000-0000-0000-000000000000";
        const dto = {
            userId: userId,
            personId: $("#PersonId").val().trim() || null,
            cardNo: $("#CardNo").val().trim(),
            personName: $("#PersonName").val().trim(),
            personFamily: $("#PersonFamily").val().trim(),
            displayName: $("#DisplayName").val().trim(),
            isActive: $("input[name=IsActive]:checked").val() === "1",
            userName: $("#UserName").val().trim(),
            password: $("#Password").val().trim(),
            twoFactorEnabled: false
        };

        let url = "/Api/User/add";
        let method = "POST";
        if (userId) {
            url = "/Api/User/update";
            method = "PUT";
        }

        $.ajax({
            url: url,
            method: method,
            contentType: "application/json",
            data: JSON.stringify(dto)
        })
            .done(() => {
                toastr.success(userId ? "ویرایش انجام شد" : "کاربر اضافه شد");
                $("#modalUser").modal("hide");
                loadAllUsers();
            })
            .fail(xhr => {
                $("#formUser .form-control").removeClass("is-invalid");
                $("#formUser .invalid-feedback").text("");

                let hasFieldErrors = false;

                if (xhr.responseJSON?.errors) {
                    const errorDict = xhr.responseJSON.errors;

                    const nameLookup = {};
                    $("#formUser [name]").each(function () {
                        nameLookup[$(this).attr("name").toLowerCase()] = $(this);
                    });

                    for (const fieldName in errorDict) {
                        const cleanFieldName = fieldName.replace(/^\$\./, "").toLowerCase();
                        const errorMessages = errorDict[fieldName];

                        const field = nameLookup[cleanFieldName];
                        if (field) {
                            hasFieldErrors = true;
                            if (cleanFieldName === "personid") {
                                const searchBox = $("#PersonSearch");
                                searchBox.addClass("is-invalid");
                                searchBox.closest(".input-group").find(".invalid-feedback")
                                    .text(errorMessages[0]);
                            } else {
                                field.addClass("is-invalid");
                                const feedbackEl = field.siblings(".invalid-feedback").length
                                    ? field.siblings(".invalid-feedback")
                                    : field.parent().find(".invalid-feedback");
                                feedbackEl.text(errorMessages[0]);
                            }
                        }
                    }
                }

                if (!hasFieldErrors) {
                    toastr.error(xhr.responseJSON?.message || "خطا در ذخیره‌سازی");
                }
            });

    }

    // Search users by keyword
    function onSearchUser() {
        const q = $(this).val().trim().toLowerCase();
        const filtered = q
            ? allUsers.filter(u =>
                `${u.userName} ${u.displayName}`.toLowerCase().includes(q)
            )
            : allUsers;
        renderUserTable(filtered);
    }

    // Load all personnel
    function loadAllPersons() {
        return $.get("/Api/Person/accessible")
            .done(data => {
                allPersons = data || [];
                renderAllPersonsTable(allPersons);
            })
            .fail(() => toastr.error("خطا در بارگذاری پرسنل"));
    }

    // Render personnel modal table
    function renderAllPersonsTable(list) {
        const tbody = $("#AllPersonsTable tbody").empty();
        list.forEach((p, i) => {
            $("<tr>")
                .data("id", p.personId)
                .data("name", p.personName)
                .data("family", p.personFamily)
                .data("cardno", p.cardNo)
                .data("nationalcode", p.nationalCode)
                .append(`<td>${i + 1}</td>`)
                .append(`<td>${p.personName}</td>`)
                .append(`<td>${p.personFamily}</td>`)
                .append(`<td>${p.cardNo}</td>`)
                .append(`<td>${p.nationalCode}</td>`)
                .appendTo(tbody);
        });
    }

    // Live search for personnel
    function onPersonLiveSearch() {
        const keyword = $(this).val().trim().toLowerCase();
        const resultsBox = $("#PersonSearchResults").empty();
        if (keyword.length < 2) {
            return resultsBox.hide();
        }
        const filtered = allPersons
            .filter(p => {
                const fullName = (p.personName + " " + (p.personFamily || "")).toLowerCase();
                const isBlockedExactName = fullName === "مدیر سیستم admin";
                const matches = fullName.includes(keyword);
                return matches && !isBlockedExactName;
            })
            .slice(0, 8);
        if (!filtered.length) {
            return resultsBox.hide();
        }
        filtered.forEach(p => {
            resultsBox.append(
                `<a href="#" class="list-group-item list-group-item-action"
               data-id="${p.personId}"
               data-cardno="${p.cardNo || ""}">
               ${p.personName} ${p.personFamily || ""}
             </a>`
            );
        });
        resultsBox.show();
    }

    // Handle person selection from live search
    function onPersonSearchSelect(e) {
        e.preventDefault();
        const $a = $(this);
        const name = $a.text();
        const pid = $a.data("id");
        const card = $a.data("cardno") || "";
        $("#PersonSearch").val(name);
        $("#PersonId").val(pid);
        $("#UserName").val(card);
        $("#DisplayName").val(name);
        $("#PersonSearchResults").hide();
    }

    // Close live search on outside click
    function closePersonSearchResults(e) {
        if (!$(e.target).closest("#PersonSearch, #PersonSearchResults").length) {
            $("#PersonSearchResults").hide();
        }
    }

    // Reset form fields
    function resetForm(clearValidation) {
        const form = $("#formUser")[0];
        form.reset();
        if (clearValidation) {
            form.classList.remove("was-validated");
        }
        $("#PersonId, #UserId").val("");
        $("#Password").val(""); 
        $("#PersonSearchResults").hide();
    }
});
