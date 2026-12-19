// Immediately invoked function to override fetch
(function () {
    const originalFetch = window.fetch.bind(window);

    // Extract URL string from different input types
    function getUrlString(input) {
        if (typeof input === "string") return input;
        if (input instanceof Request) return input.url;
        try { return String(input); } catch { return ""; }
    }

    // Detect if URL points to an API endpoint
    function isApiUrl(url) {
        if (!url) return false;
        try {
            const u = new URL(url, window.location.origin);
            return u.pathname.startsWith("/api/");
        } catch {
            return url.startsWith("/api/");
        }
    }

    // Read JWT token from localStorage or sessionStorage
    function readTokenFromStorage() {
        try { const t = localStorage.getItem("jwt"); if (t) return t; } catch { }
        try { const t = sessionStorage.getItem("jwt"); if (t) return t; } catch { }
        try {
            const dynamicKey = window && window.__JWT_KEY;
            if (dynamicKey) {
                return localStorage.getItem(dynamicKey) || sessionStorage.getItem(dynamicKey);
            }
        } catch { }
        return null;
    }

    // Create a clone of the Request object with Authorization header
    function cloneRequestWithAuth(req, token) {
        const newHeaders = new Headers(req.headers || {});
        newHeaders.set("Authorization", `Bearer ${token}`);
        return new Request(req.url, {
            method: req.method,
            headers: newHeaders,
            body: req.body,
            mode: req.mode,
            credentials: 'include',
            cache: req.cache,
            redirect: req.redirect,
            referrer: req.referrer,
            referrerPolicy: req.referrerPolicy,
            integrity: req.integrity,
            keepalive: req.keepalive,
            signal: req.signal
        });
    }

    // Override window.fetch to inject JWT into API requests
    window.fetch = async function (input, init) {
        try {
            const url = getUrlString(input);
            const token = readTokenFromStorage();

            if (isApiUrl(url)) {
                init = init || {};
                init.credentials = 'include';

                if (token) {
                    if (input instanceof Request) {
                        return originalFetch(cloneRequestWithAuth(input, token));
                    }
                    if (init.headers instanceof Headers) {
                        init.headers.set("Authorization", `Bearer ${token}`);
                    } else if (Array.isArray(init.headers)) {
                        init.headers = new Headers(init.headers);
                        init.headers.set("Authorization", `Bearer ${token}`);
                    } else {
                        init.headers = Object.assign({}, init.headers || {}, { Authorization: `Bearer ${token}` });
                    }
                }
            }
            return originalFetch(input, init);
        } catch {
            return originalFetch(input, init);
        }
    };
})();
