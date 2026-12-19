(function () {
    "use strict";

    $(document).ready(function () {

        // Toastr global configuration
        toastr.options = { positionClass: "toast-bottom-left", progressBar: true, timeOut: 3000 };

        let allUsers = [], allRoles = [];
        let selectedUser = null, selectedRole = null;

        init();

        // Initialize module
        function init() {
            bindUI();
            loadAllUsers();
            loadAllRoles();
            initTrees();
        }

        // Bind UI events and actions
        function bindUI() {
            /** ----- USERS ----- **/
            $("#UserSearch").on("input", userLiveSearch);
            $("#UserSearchResults").on("click", "a", userSelectFromList);
            $(document).on("click", hideUserSearchResults);

            $("#ShowAllUsers").on("click", function () {
                selectedUser = null;
                $("#AllUsersModal").modal({ backdrop: 'static', keyboard: false }).modal("show");
            });

            $("#AllUsersTable tbody").on("click", "tr", function () {
                $("#AllUsersTable tbody tr").removeClass("selected-row");
                $(this).addClass("selected-row");
                selectedUser = {
                    userId: $(this).data("id"),
                    userName: $(this).data("username"),
                    displayName: $(this).data("display")
                };
            });

            $("#btnSelectUser").on("click", function () {
                if (!selectedUser) { toastr.warning("لطفاً ابتدا یک کاربر را انتخاب کنید"); return; }
                $("#SelectedUserId").val(selectedUser.userId);
                $("#UserSearch").val(selectedUser.displayName || selectedUser.userName);
                $("#AllUsersModal").modal("hide");
                loadFunctionsTree("#UserFunctionTree", `/api/UserFunction/${selectedUser.userId}`);
            });

            $("#btnSaveUserAccess").on("click", function () {
                if (!selectedUser) { toastr.warning("لطفاً ابتدا یک کاربر را انتخاب کنید"); return; }
                let fnIds = $("#UserFunctionTree").jstree("get_checked", true).map(n => parseInt(n.id));
                $.ajax({
                    url: "/api/UserFunction/assign",
                    method: "POST",
                    contentType: "application/json",
                    data: JSON.stringify({ userId: selectedUser.userId, functionIds: fnIds })
                }).done(() => toastr.success("دسترسی‌های کاربر ذخیره شد"))
                    .fail(xhr => toastr.error(`خطا در ذخیره‌سازی (${xhr.status})`));
            });

            /** ----- ROLES ----- **/
            $("#RoleSearch").on("input", roleLiveSearch);
            $("#RoleSearchResults").on("click", "a", roleSelectFromList);
            $(document).on("click", hideRoleSearchResults);

            $("#ShowAllRoles").on("click", function () {
                selectedRole = null;
                $("#AllRolesModal").modal({ backdrop: 'static', keyboard: false }).modal("show");
                loadRolesTree();
            });

            $("#btnSelectRoleTree").on("click", function () {
                let selIds = $("#AllRolesTree").jstree("get_selected", true);
                if (!selIds.length) { toastr.warning("لطفاً ابتدا یک نقش را انتخاب کنید"); return; }
                let node = selIds[0];
                selectedRole = {
                    roleId: parseInt(node.id),
                    roleName: node.original.roleName,
                    roleTitle: node.text
                };
                $("#SelectedRoleId").val(selectedRole.roleId);
                $("#RoleSearch").val(selectedRole.roleTitle || selectedRole.roleName);
                $("#AllRolesModal").modal("hide");
                loadFunctionsTree("#RoleFunctionTree", `/api/RoleFunction/${selectedRole.roleId}`);
            });

            $("#btnSaveRoleAccess").on("click", function () {
                if (!selectedRole) { toastr.warning("لطفاً ابتدا یک نقش را انتخاب کنید"); return; }
                let fnIds = $("#RoleFunctionTree").jstree("get_checked", true).map(n => parseInt(n.id));
                $.ajax({
                    url: "/api/RoleFunction/assign",
                    method: "POST",
                    contentType: "application/json",
                    data: JSON.stringify({ roleId: selectedRole.roleId, functionIds: fnIds })
                }).done(() => toastr.success("دسترسی‌های نقش ذخیره شد"))
                    .fail(xhr => toastr.error(`خطا در ذخیره‌سازی (${xhr.status})`));
            });
        }

        // Initialize empty jsTree components
        function initTrees() {
            $("#UserFunctionTree, #RoleFunctionTree").jstree({
                core: { data: [], themes: { icons: false }, check_callback: true },
                plugins: ["checkbox"],
                checkbox: { three_state: true, cascade: "up+down" }
            });
        }

        // Fetch and store all users
        function loadAllUsers() {
            $.get("/Api/User/accessible")
                .done(res => { allUsers = res.data || res; renderUsersTable(); })
                .fail(() => toastr.error("خطا در بارگذاری کاربران"));
        }

        // Render user list in table format
        function renderUsersTable() {
            const $tbody = $("#AllUsersTable tbody").empty();
            allUsers.forEach((u, i) => {
                $("<tr>").data("id", u.userId).data("username", u.userName).data("display", u.displayName)
                    .append(`<td>${i + 1}</td><td>${u.userName || ""}</td><td>${u.displayName || ""}</td>`)
                    .appendTo($tbody);
            });
        }

        // Handle live search for users
        function userLiveSearch() {
            let q = $(this).val().trim().toLowerCase();
            let $box = $("#UserSearchResults").empty();
            if (q.length < 2) return $box.hide();
            let matches = allUsers.filter(u => (`${u.userName} ${u.displayName}`.toLowerCase().includes(q))).slice(0, 8);
            if (!matches.length) return $box.hide();
            matches.forEach(u => {
                $box.append(`<a href="#" class="list-group-item list-group-item-action" data-id="${u.userId}">${u.displayName || u.userName}</a>`);
            });
            $box.show();
        }

        // Select a user from search results
        function userSelectFromList(e) {
            e.preventDefault();
            let uid = $(this).data("id");
            let user = allUsers.find(u => u.userId === uid);
            if (!user) return;
            selectedUser = user;
            $("#SelectedUserId").val(user.userId);
            $("#UserSearch").val(user.displayName || user.userName);
            $("#UserSearchResults").hide();
            loadFunctionsTree("#UserFunctionTree", `/api/UserFunction/${user.userId}`);
        }

        // Hide user search dropdown if clicked outside
        function hideUserSearchResults(e) {
            if (!$(e.target).closest("#UserSearch, #UserSearchResults").length) $("#UserSearchResults").hide();
        }

        // Fetch and store all roles
        function loadAllRoles() {
            $.get("/api/Role/all")
                .done(res => { allRoles = res.data || res; })
                .fail(() => toastr.error("خطا در بارگذاری نقش‌ها"));
        }

        // Handle live search for roles
        function roleLiveSearch() {
            let q = $(this).val().trim().toLowerCase();
            let $box = $("#RoleSearchResults").empty();
            if (q.length < 2) return $box.hide();
            if (!allRoles.length) return $box.hide();
            let matches = allRoles.filter(r => (`${r.roleTitle} ${r.roleName}`.toLowerCase().includes(q))).slice(0, 8);
            if (!matches.length) return $box.hide();
            matches.forEach(r => {
                $box.append(`<a href="#" class="list-group-item list-group-item-action" data-id="${r.roleId}">${r.roleTitle || r.roleName}</a>`);
            });
            $box.show();
        }

        // Select a role from search results
        function roleSelectFromList(e) {
            e.preventDefault();
            let rid = $(this).data("id");
            let role = allRoles.find(r => r.roleId === rid);
            if (!role) return;
            selectedRole = role;
            $("#SelectedRoleId").val(role.roleId);
            $("#RoleSearch").val(role.roleTitle || role.roleName);
            $("#RoleSearchResults").hide();
            loadFunctionsTree("#RoleFunctionTree", `/api/RoleFunction/${role.roleId}`);
        }

        // Hide role search dropdown if clicked outside
        function hideRoleSearchResults(e) {
            if (!$(e.target).closest("#RoleSearch, #RoleSearchResults").length) $("#RoleSearchResults").hide();
        }

        // Render all roles into jsTree (for modal)
        function loadRolesTree() {
            let treeData = allRoles.map(r => ({
                id: r.roleId.toString(),
                parent: (r.parentId && r.parentId > 0) ? r.parentId.toString() : "#",
                text: r.roleTitle || r.roleName || "(بدون عنوان)",
                roleName: r.roleName,
                order: r.order ?? 0
            }));
            treeData.sort((a, b) => a.order - b.order);
            $("#AllRolesTree").jstree("destroy").off().jstree({
                core: { data: treeData, themes: { icons: false }, check_callback: true },
                plugins: ["wholerow"]
            });
        }

        // Load functions into jsTree with pre-selected nodes
        function loadFunctionsTree(trgSelector, apiUrl) {
            $.get(apiUrl).done(resSel => {
                let selectedRaw = Array.isArray(resSel.recordId) ? resSel.recordId :
                    Array.isArray(resSel.data) ? resSel.data :
                        Array.isArray(resSel) ? resSel : [];
                let selectedStr = selectedRaw.map(item => item && typeof item === "object"
                    ? (item.functionId ?? item.id ?? "").toString()
                    : item.toString()
                ).filter(id => id);

                $.get("/api/Function/all").done(resAll => {
                    let allFn = Array.isArray(resAll.data) ? resAll.data :
                        Array.isArray(resAll) ? resAll : [];
                    allFn = allFn.filter(f => f.functionId !== 13);
                    let treeData = allFn.map(f => ({
                        id: f.functionId.toString(),
                        parent: (f.parentId && +f.parentId > 0) ? f.parentId.toString() : "#",
                        text: f.functionTitle || "(بدون عنوان)",
                        order: f.order ?? 0,
                        state: { selected: selectedStr.includes(f.functionId.toString()), opened: false }
                    }));
                    treeData.sort((a, b) => a.order - b.order);
                    $(trgSelector).jstree("destroy").off().jstree({
                        core: { data: treeData, themes: { icons: false }, check_callback: true },
                        plugins: ["checkbox"],
                        checkbox: { three_state: true, cascade: "up+down" }
                    }).on("ready.jstree", (e, data) => data.instance.select_node(selectedStr));
                }).fail(() => toastr.error("خطا در بارگذاری منوها"));
            }).fail(() => toastr.error("خطا در بارگذاری دسترسی‌های موجود"));
        }
    });
})();
