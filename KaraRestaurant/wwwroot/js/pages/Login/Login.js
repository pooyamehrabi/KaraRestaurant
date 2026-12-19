// Configure Toastr options
toastr.options = {
    positionClass: "toast-bottom-left",
    progressBar: true,
    closeButton: true,
    timeOut: 5000
};

let captchaId = null;
let loadingCaptcha = false;

// Return server error message or default
function serverMessageOrDefault(json, defaultMsg) {
    if (!json) return defaultMsg;
    const keys = ["message", "Message", "msg", "error", "errors"];
    for (const k of keys) {
        if (json[k]) return json[k];
    }
    if (json.data && typeof json.data === "object") {
        for (const k of keys) {
            if (json.data[k]) return json.data[k];
        }
    }
    return defaultMsg;
}

// Load captcha from server
async function loadCaptcha() {
    if (loadingCaptcha) return;
    loadingCaptcha = true;
    try {
        const res = await fetch("/api/captcha", {
            method: "GET",
            cache: "no-cache",
            credentials: "include"
        });
        if (!res.ok) {
            const err = await res.json().catch(() => null);
            toastr.error(serverMessageOrDefault(err, "خطا در دریافت کپچا از سرور"));
            document.getElementById("captchaImage")?.removeAttribute("src");
            return;
        }
        const data = await res.json();
        captchaId = data.captchaId ?? data.CaptchaId ?? data.id ?? null;

        const img = document.getElementById("captchaImage");
        if (!img) return;
        const b64 = data.captchaBase64 ?? data.CaptchaBase64;
        const url = data.captchaUrl ?? data.CaptchaUrl;
        if (b64) {
            img.src = `data:image/png;base64,${b64}`;
        } else if (url) {
            img.src = url + (url.includes("?") ? "&" : "?") + `t=${Date.now()}`;
        } else {
            img.removeAttribute("src");
        }
    } catch {
        toastr.error("خطا در بارگذاری کد امنیتی");
        document.getElementById("captchaImage")?.removeAttribute("src");
    } finally {
        loadingCaptcha = false;
    }
}

// Get invalid-feedback element for a given input
function getFeedback(input) {
    const formGroup = input.closest(".form-group");
    return formGroup ? formGroup.querySelector(".invalid-feedback") : null;
}

// Hide all validation feedback messages
function hideAllFeedback() {
    document.querySelectorAll("#loginForm .invalid-feedback")
        .forEach(el => el.style.display = "none");
}

// Reset all validation states
function resetValidation() {
    hideAllFeedback();
    document.querySelectorAll("#loginForm input")
        .forEach(inp => inp.classList.remove("is-valid", "is-invalid"));
}

// Attach real-time validation
function attachRealtimeValidation() {
    document.querySelectorAll("#loginForm input[required]").forEach(input => {
        input.addEventListener("input", () => {
            const feedback = getFeedback(input);
            if (input.value.trim() !== "") {
                input.classList.remove("is-invalid");
                input.classList.add("is-valid");
                if (feedback) feedback.style.display = "none";
            }
        });
    });
}

// DOM event listeners and form handling
document.addEventListener("DOMContentLoaded", () => {
    hideAllFeedback();
    attachRealtimeValidation();
    loadCaptcha();

    // Refresh captcha on click
    document.getElementById("refreshCaptcha")?.addEventListener("click", e => {
        e.preventDefault();
        loadCaptcha();
    });

    // Toggle password visibility
    document.getElementById("togglePassword")?.addEventListener("click", function () {
        const pw = document.getElementById("password");
        if (!pw) return;
        pw.type = pw.type === "password" ? "text" : "password";
        const icon = this.querySelector("i");
        icon.classList.toggle("fa-eye");
        icon.classList.toggle("fa-eye-slash");
    });

    // Login form submit handler
    const loginForm = document.getElementById("loginForm");
    if (!loginForm) return;

    loginForm.addEventListener("submit", async e => {
        e.preventDefault();

        // Reset all validation states
        resetValidation();

        // Validate required fields
        let hasError = false;
        loginForm.querySelectorAll("input[required]").forEach(input => {
            const fb = getFeedback(input);
            if (input.value.trim() === "") {
                input.classList.add("is-invalid");
                if (fb) fb.style.display = "block";
                hasError = true;
            } else {
                input.classList.add("is-valid");
                if (fb) fb.style.display = "none";
            }
        });
        if (hasError) return;

        // Validate captcha field
        const captchaInput = document.getElementById("captchaInput");
        const captchaFb = getFeedback(captchaInput);
        if (!captchaInput.value.trim()) {
            captchaInput.classList.add("is-invalid");
            if (captchaFb) captchaFb.style.display = "block";
            return;
        }

        const submitBtn = loginForm.querySelector("button[type='submit']");
        submitBtn.disabled = true;

        // Server-side captcha check
        try {
            const capRes = await fetch("/api/captcha/validate", {
                method: "POST",
                credentials: "include",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    captchaId,
                    captchaText: captchaInput.value.trim()
                })
            });
            const capData = await capRes.json().catch(() => null);
            const capOk = capRes.ok && (capData?.success || capData?.isValid);
            if (!capOk) {
                toastr.error(serverMessageOrDefault(capData, "کد امنیتی اشتباه است"));
                captchaInput.classList.add("is-invalid");
                if (captchaFb) captchaFb.style.display = "block";
                await loadCaptcha();
                captchaInput.value = "";
                submitBtn.disabled = false;
                return;
            }
        } catch {
            toastr.error("خطا در بررسی کد امنیتی");
            submitBtn.disabled = false;
            return;
        }

        // Send login request
        const payload = {
            username: document.getElementById("username").value.trim(),
            password: document.getElementById("password").value.trim(),
            rememberMe: document.getElementById("rememberMe").checked
        };
        try {
            const res = await fetch("/api/auth/login", {
                method: "POST",
                credentials: "include",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
            const body = await res.json().catch(() => null);
            if (!res.ok || !body?.success) {
                toastr.error(serverMessageOrDefault(body, "اطلاعات ورود نامعتبر است"));
                submitBtn.disabled = false;
                return;
            }

            // Store JWT in browser storage
            const token = body.token;
            if (token) {
                if (payload.rememberMe) localStorage.setItem("jwt", token);
                else sessionStorage.setItem("jwt", token);
            }

            toastr.success("ورود با موفقیت انجام شد");
            setTimeout(() => {
                window.location.href = "/Personnel/Index";
            }, 1000);
        } catch {
            toastr.error("خطای شبکه یا سرور");
        } finally {
            submitBtn.disabled = false;
        }
    });
});
