// Dynamic Right Sidebar Menu Loader
(function () {
    const endpoint = '/api/FunctionAccess/my-functions';
    const containerId = 'right-panel-menus';
    const spinnerHtml = '<div class="rp-loading p-3">در حال بارگذاری منوها...</div>';
    const emptyHtml = '<div class="rp-empty p-3">منویی یافت نشد.</div>';
    const errorHtml = (msg) => `<div class="rp-error p-3 text-danger">خطا در بارگذاری منوها: ${escapeHtml(msg)}</div>`;

    // Retrieve authentication token if applicable
    function getAuthToken() { return null; }

    // Simple HTML escape utility
    function escapeHtml(str) {
        if (str === null || str === undefined) return '';
        return String(str).replace(/[&<>"'`=\/]/g, s => ({
            '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;',
            "'": '&#39;', '/': '&#x2F;', '`': '&#x60;', '=': '&#x3D;'
        })[s]);
    }

    // Generate HTML for the menu tree
    function renderMenus(data) {
        if (!Array.isArray(data) || data.length === 0) return emptyHtml;

        function hasChildren(item) {
            return Array.isArray(item.children) && item.children.length > 0;
        }

        function getIconClass(item, level) {
            const defaultIcon = level === 0 ? 'nav-icon fas fa-circle' : 'far fa-circle nav-icon';
            let iconClass = (item.icon && item.icon.trim()) ? item.icon.trim() : defaultIcon;
            if (!iconClass.includes('nav-icon')) {
                iconClass = 'nav-icon ' + iconClass;
            }
            return iconClass;
        }

        function renderItem(item, level = 0) {
            const id = escapeHtml(item.functionId ?? item.id ?? '');
            const title = escapeHtml(item.functionTitle ?? item.title ?? 'بدون عنوان');
            const href = escapeHtml(item.href ?? item.url ?? '#');
            const icon = escapeHtml(getIconClass(item, level));
            const children = hasChildren(item) ? item.children : [];

            if (children.length === 0) {
                return `<li class="nav-item" data-id="${id}">
                    <a href="${href}" class="nav-link">
                        <i class="${icon}"></i>
                        <p>${title}</p>
                    </a>
                </li>`;
            } else {
                const childrenHtml = children.map(child => renderItem(child, level + 1)).join('');
                return `<li class="nav-item has-treeview">
                    <a href="#" class="nav-link">
                        <i class="${icon}"></i>
                        <p>
                            ${title}
                            <i class="right fas fa-angle-left"></i>
                        </p>
                    </a>
                    <ul class="nav nav-treeview">
                        ${childrenHtml}
                    </ul>
                </li>`;
            }
        }

        return `<nav class="mt-2">
            <ul class="nav nav-pills nav-sidebar flex-column" data-widget="treeview" role="menu" data-accordion="false">
                ${data.map(i => renderItem(i, 0)).join('')}
            </ul>
        </nav>`;
    }

    // Inject HTML into container and initialize Treeview
    function setContainerHtml(html) {
        const container = document.getElementById(containerId);
        if (!container) return;
        container.innerHTML = html;

        if (window.$ && $.fn.Treeview) {
            $(`[data-widget="treeview"]`).Treeview('init');
        }

        attachMenuSearch();
    }

    // Load menus via fetch API
    async function loadMenus() {
        setContainerHtml(spinnerHtml);

        const token = getAuthToken();
        const headers = { 'Accept': 'application/json' };
        if (token) headers['Authorization'] = `Bearer ${token}`;

        try {
            const resp = await fetch(endpoint, {
                method: 'GET',
                headers: headers,
                credentials: token ? 'omit' : 'include'
            });

            if (!resp.ok) {
                let serverMsg = resp.statusText || `وضعیت ${resp.status}`;
                try {
                    const errJson = await resp.json();
                    if (errJson && errJson.message) serverMsg = errJson.message;
                } catch (_) { }
                setContainerHtml(errorHtml(serverMsg));
                return;
            }

            const json = await resp.json();
            const payload = (json && json.data) ? json.data : json;

            const tree = buildTreeIfNeeded(payload);
            const html = renderMenus(tree);
            setContainerHtml(html);
            tryAutoActivateCurrentLink();

        } catch (ex) {
            setContainerHtml(errorHtml(ex.message || 'خطای ناشناخته'));
        }
    }

    // Convert flat list to tree if needed
    function buildTreeIfNeeded(items) {
        if (!Array.isArray(items)) return [];
        const hasParentField = items.some(i => i.parentId !== undefined && i.parentId !== null);
        if (!hasParentField) return items;

        const map = new Map();
        items.forEach(it => map.set(String(it.functionId ?? it.id ?? ''), Object.assign({}, it, { children: [] })));

        const roots = [];
        items.forEach(it => {
            const id = String(it.functionId ?? it.id ?? '');
            const parentId = it.parentId ? String(it.parentId) : null;
            if (parentId && map.has(parentId)) {
                map.get(parentId).children.push(map.get(id));
            } else {
                roots.push(map.get(id));
            }
        });

        return roots;
    }

    // Auto-activate the current link in the menu
    function tryAutoActivateCurrentLink() {
        try {
            const currentPath = window.location.pathname.toLowerCase();
            const links = document.querySelectorAll(`#${containerId} a.nav-link`);
            links.forEach(a => {
                const href = a.getAttribute('href') || '';
                if (href !== '#' && href !== '' && href !== '/') {
                    const url = (new URL(href, window.location.origin)).pathname.toLowerCase();
                    if (url === currentPath) {
                        a.classList.add('active');
                        let parent = a.parentElement;
                        while (parent && parent !== document.body) {
                            if (parent.classList.contains('nav-item')) {
                                parent.classList.add('menu-open');
                                const link = parent.querySelector(':scope > a.nav-link');
                                if (link) link.classList.add('active');
                            }
                            parent = parent.parentElement;
                        }
                    }
                }
            });
        } catch (e) { }
    }

    // Attach menu search functionality and clear icon handling
    function attachMenuSearch() {
        const searchInput = document.querySelector('.form-control-sidebar');
        const clearIcon = document.querySelector('.clear-search-icon');
        if (!searchInput || !clearIcon) return;

        searchInput.addEventListener('input', function () {
            const term = this.value.trim().toLowerCase();
            clearIcon.style.display = term.length > 0 ? 'block' : 'none';

            const menuItems = document.querySelectorAll(`#${containerId} li.nav-item`);
            menuItems.forEach(li => {
                const link = li.querySelector(':scope > a.nav-link p');
                const text = link ? link.textContent.trim().toLowerCase() : '';
                const matches = text.includes(term);

                let childMatches = false;
                const children = li.querySelectorAll('.nav-treeview li.nav-item');
                children.forEach(childLi => {
                    const childLink = childLi.querySelector(':scope > a.nav-link p');
                    const childText = childLink ? childLink.textContent.trim().toLowerCase() : '';
                    const match = childText.includes(term);
                    childLi.style.display = match || term === '' ? '' : 'none';
                    if (match) childMatches = true;
                });

                if (matches || childMatches || term === '') {
                    li.style.display = '';
                    if (childMatches && term) {
                        li.classList.add('menu-open');
                    } else {
                        li.classList.remove('menu-open');
                    }
                } else {
                    li.style.display = 'none';
                }
            });
        });

        clearIcon.addEventListener('click', () => {
            searchInput.value = '';
            clearIcon.style.display = 'none';
            searchInput.dispatchEvent(new Event('input'));
        });
    }

    // Expose public API
    window.RightPanel = { loadMenus };

    // Initialize on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', loadMenus);
    } else {
        loadMenus();
    }
})();
