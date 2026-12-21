/* ======================================
   COMMON APP FUNCTIONALITY
====================================== */

// Initialize Lucide Icons
document.addEventListener("DOMContentLoaded", () => {
    if (window.lucide) {
        lucide.createIcons();
    }
});


/* ======================================
   MOBILE SIDEBAR
====================================== */

const sidebar = document.getElementById("sidebar");
const sidebarBackdrop = document.getElementById("sidebarBackdrop");

const mobileMenuBtn = document.getElementById("mobileMenuBtn");
const closeSidebarBtn = document.getElementById("closeSidebarBtn");

function openMobileSidebar() {
    if (!sidebar || !sidebarBackdrop) return;

    sidebar.classList.remove("-translate-x-[115%]");
    sidebarBackdrop.classList.remove("hidden");
}

function closeMobileSidebar() {
    if (!sidebar || !sidebarBackdrop) return;

    sidebar.classList.add("-translate-x-[115%]");
    sidebarBackdrop.classList.add("hidden");
}

mobileMenuBtn?.addEventListener("click", openMobileSidebar);

closeSidebarBtn?.addEventListener("click", closeMobileSidebar);

sidebarBackdrop?.addEventListener("click", closeMobileSidebar);


/* ======================================
   COMMON TOAST NOTIFICATION
====================================== */

function showToast(message) {
    const toast = document.getElementById("toast");
    const toastMsg = document.getElementById("toastMsg");

    if (!toast || !toastMsg) return;

    toastMsg.textContent = message;

    toast.classList.remove("hidden");
    toast.classList.add("flex");

    clearTimeout(window.toastTimeout);

    window.toastTimeout = setTimeout(() => {
        toast.classList.add("hidden");
        toast.classList.remove("flex");
    }, 3000);
}