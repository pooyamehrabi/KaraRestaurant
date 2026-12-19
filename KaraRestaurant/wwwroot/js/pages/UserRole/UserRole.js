(function () {
    "use strict";

    $(document).ready(function () {

        // Configure toastr notifications
        toastr.options = {
            positionClass: "toast-bottom-left",
            progressBar: true,
            timeOut: 3000
        };

        // Global variables for storing data
        let allUsers = [];
        let allRoles = [];
        let selectedUser = null;

        // Entry point
        init();

        // Initialize page
        function init() {
            bindEvents();
            loadAllUsers();
            loadAllRoles();
            initTree();
        }

        // Bind all UI events
        function bindEvents() {
            // Live search in user input
            $("#UserSearch").on("input", onUserLiveSearch);
            $("#UserSearchResults").on("click", "a", onUserSearchSelect);
            $(document).on("click", closeUserSearchResults);

            // Open modal to view all users
            $("#ShowAllUsers").on("click", function () {
                selectedUser = null;
                $("#AllUsersModal").modal({ backdrop: "static", keyboard: false }).modal("show");
            });

            // Select a row in all users table
            $("#AllUsersTable tbody").on("click", "tr", function () {
                $("#AllUsersTable tbody tr").removeClass("selected-row");
                $(this).addClass("selected-row");
                selectedUser = {
                    userId: $(this).data("id"),
                    userName: $(this).data("username"),
                    displayName: $(this).data("display")
                };
            });

            // Confirm selected user and load their roles
            $("#btnSelectUser").on("click", function () {
                if (!selectedUser) {
                    toastr.warning("لطفاً ابتدا یک کاربر را انتخاب کنید");
                    return;
                }
                $("#SelectedUserId").val(selectedUser.userId);
                $("#UserSearch").val(selectedUser.displayName || selectedUser.userName);
                $("#AllUsersModal").modal("hide");
                loadRolesTree(`/Api/UserRole/${selectedUser.userId}`);
            });

            // Keep modal body scroll if other modal open
            $("#AllUsersModal").on("hidden.bs.modal", function () {
                if ($(".modal.show").length) {
                    $("body").addClass("modal-open");
                }
            });

            // Save the selected roles
            $("#btnSaveRoles").on("click", onSaveRoles);
        }

        // Initialize empty jsTree
        function initTree() {
            $("#RoleTree").jstree({
                core: {
                    data: [],
                    themes: { icons: false },
                    check_callback: true
                },
                plugins: ["checkbox"],
                checkbox: { three_state: true, cascade: "up+down" }
            });
        }

        // Load all users from API
        function loadAllUsers() {
            $.get("/Api/User/accessible")
                .done(function (res) {
                    allUsers = res || [];
                    renderAllUsersTable();
                })
                .fail(() => toastr.error("خطا در دریافت لیست کاربران"));
        }

        // Load all roles from API
        function loadAllRoles() {
            $.get("/Api/Role/all")
                .done(function (res) {
                    allRoles = res || [];
                })
                .fail(() => toastr.error("خطا در دریافت لیست نقش‌ها"));
        }

        // Render all users in table modal
        function renderAllUsersTable() {
            const tbody = $("#AllUsersTable tbody").empty();
            allUsers.forEach((u, i) => {
                $("<tr>")
                    .data("id", u.userId)
                    .data("username", u.userName)
                    .data("display", u.displayName)
                    .append(`<td>${i + 1}</td>`)
                    .append(`<td>${u.userName || ""}</td>`)
                    .append(`<td>${u.displayName || ""}</td>`)
                    .appendTo(tbody);
            });
        }

        // Load roles tree with pre-selected roles for a user
        function loadRolesTree(apiUrl) {
            $.get(apiUrl)
                .done(function (selectedRoles) {
                    const selectedIds = Array.isArray(selectedRoles) ? selectedRoles.map(r => r.toString()) : [];

                    const treeData = allRoles.map(r => {
                        return {
                            id: r.roleId.toString(),
                            parent: (r.parentId && r.parentId > 0) ? r.parentId.toString() : "#",
                            text: r.roleName || "(بدون عنوان)",
                            state: {
                                selected: selectedIds.includes(r.roleId.toString()),
                                opened: true
                            }
                        };
                    });

                    $("#RoleTree").jstree("destroy").jstree({
                        core: {
                            data: treeData,
                            themes: { icons: false },
                            check_callback: true
                        },
                        plugins: ["checkbox"],
                        checkbox: { three_state: true, cascade: "up+down" }
                    });
                })
                .fail(() => toastr.error("خطا در دریافت نقش‌های کاربر"));
        }

        // Handle live search for users in input
        function onUserLiveSearch() {
            const query = $(this).val().trim().toLowerCase();
            const box = $("#UserSearchResults").empty();
            if (query.length < 2) return box.hide();

            const matches = allUsers
                .filter(u => (`${u.userName} ${u.displayName}`).toLowerCase().includes(query))
                .slice(0, 8);

            if (!matches.length) return box.hide();

            matches.forEach(u => {
                box.append(`
                    <a href="#" class="list-group-item list-group-item-action" data-id="${u.userId}">
                        ${u.displayName || u.userName}
                    </a>`);
            });
            box.show();
        }

        // Select user from live search results
        function onUserSearchSelect(e) {
            e.preventDefault();
            const uid = $(this).data("id");
            const user = allUsers.find(u => u.userId === uid);
            if (!user) return;
            selectedUser = user;
            $("#SelectedUserId").val(uid);
            $("#UserSearch").val(user.displayName || user.userName);
            $("#UserSearchResults").hide();
            loadRolesTree(`/Api/UserRole/${uid}`);
        }

        // Close the user search dropdown if clicked outside
        function closeUserSearchResults(e) {
            if (!$(e.target).closest("#UserSearch, #UserSearchResults").length) {
                $("#UserSearchResults").hide();
            }
        }

        // Save roles assigned to user
        function onSaveRoles() {
            const userId = $("#SelectedUserId").val();
            if (!userId) {
                toastr.warning("لطفاً ابتدا یک کاربر را انتخاب کنید");
                return;
            }
            const roleIds = $("#RoleTree").jstree("get_checked", true).map(node => parseInt(node.id, 10));
            $.ajax({
                url: "/Api/UserRole/assignlist",
                method: "POST",
                contentType: "application/json",
                data: JSON.stringify({ UserId: userId, RoleIds: roleIds })
            })
                .done(() => toastr.success("نقش‌ها با موفقیت ذخیره شدند"))
                .fail(xhr => toastr.error(`خطا در ذخیره نقش‌ها (HTTP ${xhr.status})`));
        }
    });

})();
