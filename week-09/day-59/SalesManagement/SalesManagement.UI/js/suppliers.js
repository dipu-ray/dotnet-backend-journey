
/* ======================================
   SUPPLIERS MANAGEMENT - API INTEGRATION
====================================== */

// Backend API
const API_URL = "https://localhost:7212/api/Suppliers";

// Suppliers from database
let suppliers = [];

let pendingDeleteId = null;


/* ======================================
   DOM ELEMENTS
====================================== */

const supplierTableBody = document.getElementById("supplierTableBody");
const supplierCountBadge = document.getElementById("supplierCountBadge");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchInput");

// KPI Elements
const kpiTotalSuppliers = document.getElementById("kpiTotalSuppliers");
const kpiOpeningBalance = document.getElementById("kpiOpeningBalance");
const kpiWithEmail = document.getElementById("kpiWithEmail");
const kpiWithPhone = document.getElementById("kpiWithPhone");

// Supplier Modal
const supplierModal = document.getElementById("supplierModal");
const supplierForm = document.getElementById("supplierForm");
const modalTitle = document.getElementById("modalTitle");
const editSupplierId = document.getElementById("editSupplierId");

const supplierName = document.getElementById("supplierName");
const supplierPhone = document.getElementById("supplierPhone");
const supplierEmail = document.getElementById("supplierEmail");
const supplierAddress = document.getElementById("supplierAddress");
const supplierOpeningBalance = document.getElementById("supplierOpeningBalance");

// Delete Modal
const deleteModal = document.getElementById("deleteModal");
const deleteModalDesc = document.getElementById("deleteModalDesc");


/* ======================================
   HELPER FUNCTIONS
====================================== */

function escapeHtml(value) {
    if (value === null || value === undefined) return "";

    return String(value).replace(/[&<>"']/g, char => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#039;"
    })[char]);
}


function formatPrice(value) {
    return Number(value || 0).toLocaleString("en-BD", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}


function handleApiError(error, message) {
    console.error(error);
    showToast(message);
}


/* ======================================
   LOAD SUPPLIERS
====================================== */

async function loadSuppliers() {
    try {
        const response = await fetch(API_URL);

        if (!response.ok) {
            throw new Error("Failed to load suppliers.");
        }

        suppliers = await response.json();

        updateKPIs();
        renderSuppliers();

    } catch (error) {
        handleApiError(error, "Unable to load suppliers.");
    }
}


/* ======================================
   UPDATE KPI CARDS
====================================== */

function updateKPIs() {

    if (kpiTotalSuppliers) {
        kpiTotalSuppliers.textContent = suppliers.length;
    }

    if (kpiOpeningBalance) {

        const totalBalance = suppliers.reduce(
            (total, supplier) =>
                total + Number(supplier.openingBalance || 0),
            0
        );

        kpiOpeningBalance.textContent = formatPrice(totalBalance);
    }

    if (kpiWithEmail) {
        kpiWithEmail.textContent = suppliers.filter(
            supplier => supplier.email && supplier.email.trim() !== ""
        ).length;
    }

    if (kpiWithPhone) {
        kpiWithPhone.textContent = suppliers.filter(
            supplier => supplier.phone && supplier.phone.trim() !== ""
        ).length;
    }

    if (supplierCountBadge) {
        supplierCountBadge.textContent = `${suppliers.length} items`;
    }
}


/* ======================================
   RENDER SUPPLIERS
====================================== */

function renderSuppliers(data = suppliers) {

    if (!supplierTableBody) return;

    supplierTableBody.innerHTML = "";

    if (data.length === 0) {

        if (emptyState) {
            emptyState.classList.remove("hidden");
        }

        return;
    }

    if (emptyState) {
        emptyState.classList.add("hidden");
    }

    data.forEach(supplier => {

        const row = document.createElement("tr");

        row.className = "transition-colors";

        row.innerHTML = `

            <!-- 1. Supplier ID -->
            <td class="px-5 py-4 text-sm text-slate-500 dark:text-slate-400">
                ${supplier.id}
            </td>

            <!-- 2. Supplier Name -->
            <td class="px-4 py-4">
                <div class="font-semibold text-slate-800 dark:text-white">
                    ${escapeHtml(supplier.name)}
                </div>
            </td>

            <!-- 3. Phone -->
            <td class="px-4 py-4 text-sm text-slate-600 dark:text-slate-300">
                ${escapeHtml(supplier.phone || "—")}
            </td>

            <!-- 4. Email -->
            <td class="px-4 py-4 text-sm text-slate-600 dark:text-slate-300">
                ${escapeHtml(supplier.email || "—")}
            </td>

            <!-- 5. Address -->
            <td class="px-4 py-4 text-sm text-slate-600 dark:text-slate-300">
                ${escapeHtml(supplier.address || "—")}
            </td>

            <!-- 6. Opening Balance -->
            <td class="px-4 py-4 text-sm font-semibold text-slate-800 dark:text-white">
                ${formatPrice(supplier.openingBalance)}
            </td>

            <!-- 7. Action -->
            <td class="px-4 py-4">
                <div class="flex items-center justify-end gap-2">

                    <button
                        onclick="editSupplier(${supplier.id})"
                        class="p-2 rounded-lg bg-sky-500/10 border border-sky-400/20 text-sky-300 hover:bg-sky-500/20 transition"
                        title="Edit Supplier">

                        <i data-lucide="pencil" class="w-4 h-4"></i>

                    </button>

                    <button
                        onclick="openDeleteModal(${supplier.id})"
                        class="p-2 rounded-lg bg-rose-500/10 border border-rose-400/20 text-rose-300 hover:bg-rose-500/20 transition"
                        title="Delete Supplier">

                        <i data-lucide="trash-2" class="w-4 h-4"></i>

                    </button>

                </div>
            </td>

        `;

        supplierTableBody.appendChild(row);

    });

    if (window.lucide) {
        lucide.createIcons();
    }
}


/* ======================================
   SEARCH SUPPLIERS
====================================== */

function searchSuppliers() {

    const searchTerm = searchInput.value.toLowerCase().trim();

    const filteredSuppliers = suppliers.filter(supplier =>

        (supplier.name || "").toLowerCase().includes(searchTerm) ||

        (supplier.phone || "").toLowerCase().includes(searchTerm) ||

        (supplier.email || "").toLowerCase().includes(searchTerm) ||

        (supplier.address || "").toLowerCase().includes(searchTerm) ||

        String(supplier.id).includes(searchTerm)

    );

    renderSuppliers(filteredSuppliers);
}


/* ======================================
   OPEN ADD SUPPLIER MODAL
====================================== */

function openAddSupplierModal() {

    supplierForm.reset();

    editSupplierId.value = "";

    modalTitle.textContent = "Add New Supplier";

    supplierModal.classList.remove("hidden");
    supplierModal.classList.add("flex");
}


/* ======================================
   CLOSE SUPPLIER MODAL
====================================== */

function closeSupplierModal() {

    supplierModal.classList.add("hidden");
    supplierModal.classList.remove("flex");

    supplierForm.reset();

    editSupplierId.value = "";
}


/* ======================================
   EDIT SUPPLIER
====================================== */

function editSupplier(id) {

    const supplier = suppliers.find(item => item.id === id);

    if (!supplier) {
        showToast("Supplier not found.");
        return;
    }

    editSupplierId.value = supplier.id;

    supplierName.value = supplier.name || "";
    supplierPhone.value = supplier.phone || "";
    supplierEmail.value = supplier.email || "";
    supplierAddress.value = supplier.address || "";

    supplierOpeningBalance.value = supplier.openingBalance ?? 0;

    modalTitle.textContent = "Edit Supplier";

    supplierModal.classList.remove("hidden");
    supplierModal.classList.add("flex");
}


/* ======================================
   SAVE SUPPLIER (CREATE / UPDATE)
====================================== */

async function saveSupplier(event) {

    event.preventDefault();

    const id = editSupplierId.value;

    const supplierData = {

        name: supplierName.value.trim(),

        phone: supplierPhone.value.trim(),

        email: supplierEmail.value.trim() || null,

        address: supplierAddress.value.trim() || null,

        openingBalance: Number(supplierOpeningBalance.value || 0)

    };

    if (!supplierData.name || !supplierData.phone) {

        showToast("Please enter supplier name and phone.");

        return;
    }

    try {

        let response;

        if (id) {

            supplierData.id = Number(id);

            response = await fetch(`${API_URL}/${id}`, {

                method: "PUT",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(supplierData)

            });

        } else {

            response = await fetch(API_URL, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(supplierData)

            });

        }

        if (!response.ok) {
            throw new Error("Failed to save supplier.");
        }

        closeSupplierModal();

        showToast(
            id
                ? "Supplier updated successfully."
                : "Supplier added successfully."
        );

        await loadSuppliers();

    } catch (error) {

        handleApiError(error, "Unable to save supplier.");

    }
}


/* ======================================
   OPEN DELETE CONFIRMATION MODAL
====================================== */

function openDeleteModal(id) {

    const supplier = suppliers.find(item => item.id === id);

    if (!supplier) {

        showToast("Supplier not found.");

        return;
    }

    pendingDeleteId = id;

    if (deleteModalDesc) {

        deleteModalDesc.textContent =
            `Are you sure you want to delete "${supplier.name}"? This action cannot be undone.`;

    }

    deleteModal.classList.remove("hidden");
    deleteModal.classList.add("flex");
}


/* ======================================
   CLOSE DELETE MODAL
====================================== */

function closeDeleteModal() {

    deleteModal.classList.add("hidden");
    deleteModal.classList.remove("flex");

    pendingDeleteId = null;
}


/* ======================================
   DELETE SUPPLIER
====================================== */

async function confirmDeleteSupplier() {

    if (!pendingDeleteId) return;

    try {

        const response = await fetch(`${API_URL}/${pendingDeleteId}`, {

            method: "DELETE"

        });

        if (!response.ok) {
            throw new Error("Failed to delete supplier.");
        }

        closeDeleteModal();

        showToast("Supplier deleted successfully.");

        await loadSuppliers();

    } catch (error) {

        handleApiError(error, "Unable to delete supplier.");

    }
}


/* ======================================
   EVENT LISTENERS
====================================== */

document.addEventListener("DOMContentLoaded", () => {

    // Load Suppliers
    loadSuppliers();

    // Add Supplier
    document.getElementById("openAddModalBtn")
        ?.addEventListener("click", openAddSupplierModal);

    // Close Supplier Modal
    document.getElementById("closeModalBtn")
        ?.addEventListener("click", closeSupplierModal);

    document.getElementById("cancelModalBtn")
        ?.addEventListener("click", closeSupplierModal);

    // Save Supplier
    supplierForm?.addEventListener("submit", saveSupplier);

    // Search Supplier
    searchInput?.addEventListener("input", searchSuppliers);

    // Close Delete Modal
    document.getElementById("cancelDeleteBtn")
        ?.addEventListener("click", closeDeleteModal);

    // Confirm Delete
    document.getElementById("confirmDeleteBtn")
        ?.addEventListener("click", confirmDeleteSupplier);

    // Initial Icons
    if (window.lucide) {
        lucide.createIcons();
    }

});


/* ======================================
   GLOBAL FUNCTIONS
====================================== */

window.editSupplier = editSupplier;

window.openDeleteModal = openDeleteModal;
