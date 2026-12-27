/* ======================================
   THEME MANAGEMENT
====================================== */

document.addEventListener("DOMContentLoaded", () => {

    const themeButtons = document.querySelectorAll("[data-theme-btn]");

    const savedTheme = localStorage.getItem("salesManagementTheme") || "aurora";

    // Apply Theme
    function applyTheme(theme) {

        document.body.setAttribute("data-theme", theme);

        localStorage.setItem("salesManagementTheme", theme);

        // Update Active Theme Button
        themeButtons.forEach(button => {

            const isActive = button.dataset.themeBtn === theme;

            button.classList.toggle("ring-2", isActive);
            button.classList.toggle("ring-white/80", isActive);

            button.classList.toggle("opacity-65", !isActive);
            button.classList.toggle("opacity-70", !isActive);

        });
    }

    // Theme Button Click
    themeButtons.forEach(button => {

        button.addEventListener("click", () => {

            const selectedTheme = button.dataset.themeBtn;

            applyTheme(selectedTheme);

        });

    });

    // Load Saved Theme
    applyTheme(savedTheme);

});