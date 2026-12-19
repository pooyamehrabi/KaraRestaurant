// Toastr configuration for notifications
toastr.options = {
    positionClass: "toast-bottom-left",
    progressBar: true,
    closeButton: true,
    timeOut: 5000
};

// Wait for DOM to load before attaching logout handler
document.addEventListener("DOMContentLoaded", function () {
    const logoutBtn = document.getElementById("logout");

    // Attach click event to logout button
    if (logoutBtn) {
        logoutBtn.addEventListener("click", function (e) {
            e.preventDefault();

            // Remove stored JWT tokens
            localStorage.removeItem("jwt");
            sessionStorage.removeItem("jwt");

            // Call server logout API
            fetch("/api/auth/logout", {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json"
                }
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error("خطا در خروج از سیستم");
                    }
                    return response.json();
                })
                .then(data => {
                    toastr.success(data.message || "با موفقیت خارج شدید");
                    // Redirect to login page
                    window.location.href = "/login";
                })
                .catch(() => {
                    toastr.error("خروج با مشکل مواجه شد");
                });
        });
    }
});
