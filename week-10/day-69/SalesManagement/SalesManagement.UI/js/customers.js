
/* ======================================
   CUSTOMERS MANAGEMENT - API INTEGRATION
====================================== */

// Backend API
const API_URL = "https://localhost:7212/api/Customers";

let customers = [];
let selectedCustomerId = null;


/* ======================================
   DOM ELEMENTS
====================================== */

const customerTableBody = document.getElementById("customerTableBody");
const customerEmptyState = document.getElementById("customerEmptyState");
const customerSearchInput = document.getElementById("customerSearchInput");

const customerModal = document.getElementById("customerModal");
const customerModalTitle = document.getElementById("customerModalTitle");
const customerForm = document.getElementById("customerForm");

const addCustomerBtn = document.getElementById("addCustomerBtn");
const closeCustomerModalBtn = document.getElementById("closeCustomerModalBtn");
const cancelCustomerModalBtn = document.getElementById("cancelCustomerModalBtn");

const editCustomerId = document.getElementById("editCustomerId");
const customerName = document.getElementById("customerName");
const customerPhone = document.getElementById("customerPhone");
const customerEmail = document.getElementById("customerEmail");
const customerAddress = document.getElementById("customerAddress");
const customerOpeningBalance = document.getElementById("customerOpeningBalance");

const saveCustomerBtn = document.getElementById("saveCustomerBtn");

// Delete Modal Elements
const deleteCustomerModal = document.getElementById("deleteCustomerModal");
const deleteCustomerModalDesc = document.getElementById("deleteCustomerModalDesc");
const cancelDeleteCustomerBtn = document.getElementById("cancelDeleteCustomerBtn");
const confirmDeleteCustomerBtn = document.getElementById("confirmDeleteCustomerBtn");


/* ======================================
   HELPER FUNCTIONS
====================================== */

function escapeHtml(value) {

    return String(value ?? "").replace(/[&<>"']/g, character => {

        const entities = {
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#039;"
        };

        return entities[character];

    });

}


function formatPrice(value) {

    return Number(value || 0).toLocaleString("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });

}


function mapCustomer(customer) {

    return {
        id: Number(customer.id),
        name: customer.name ?? "",
        phone: customer.phone ?? "",
        email: customer.email ?? "",
        address: customer.address ?? "",
        openingBalance: Number(customer.openingBalance ?? 0)
    };

}


/* ======================================
   CUSTOMER ADD / EDIT MODAL
====================================== */

function openCustomerModal() {

    customerForm.reset();

    editCustomerId.value = "";
    customerOpeningBalance.value = "0";

    customerModalTitle.textContent = "Add Customer";

    saveCustomerBtn.innerHTML = `
        <i data-lucide="save" class="w-4 h-4"></i>
        Save Customer
    `;

    customerModal.classList.remove("hidden");
    customerModal.classList.add("flex");

    if (window.lucide) lucide.createIcons();

    customerName.focus();

}


function closeCustomerModal() {

    customerModal.classList.add("hidden");
    customerModal.classList.remove("flex");

    customerForm.reset();
    editCustomerId.value = "";

}


function openEditCustomerModal(id) {

    const customer = customers.find(item => item.id === Number(id));

    if (!customer) {
        showToast("Customer not found.");
        return;
    }

    customerForm.reset();

    editCustomerId.value = customer.id;
    customerName.value = customer.name;
    customerPhone.value = customer.phone;
    customerEmail.value = customer.email;
    customerAddress.value = customer.address;
    customerOpeningBalance.value = customer.openingBalance;

    customerModalTitle.textContent = "Edit Customer";

    saveCustomerBtn.innerHTML = `
        <i data-lucide="save" class="w-4 h-4"></i>
        Update Customer
    `;

    customerModal.classList.remove("hidden");
    customerModal.classList.add("flex");

    if (window.lucide) lucide.createIcons();

    customerName.focus();

}


// Open Add Modal
addCustomerBtn.addEventListener("click", openCustomerModal);

// Close Add/Edit Modal
closeCustomerModalBtn.addEventListener("click", closeCustomerModal);
cancelCustomerModalBtn.addEventListener("click", closeCustomerModal);

customerModal.addEventListener("click", function (event) {

    if (event.target === customerModal) {
        closeCustomerModal();
    }

});


/* ======================================
   DELETE CUSTOMER MODAL
====================================== */

function openDeleteCustomerModal(id) {

    const customer = customers.find(item => item.id === Number(id));

    if (!customer) {
        showToast("Customer not found.");
        return;
    }

    selectedCustomerId = customer.id;

    deleteCustomerModalDesc.textContent =
        `Are you sure you want to delete "${customer.name}"? This action cannot be undone.`;

    deleteCustomerModal.classList.remove("hidden");
    deleteCustomerModal.classList.add("flex");

}


function closeDeleteCustomerModal() {

    deleteCustomerModal.classList.add("hidden");
    deleteCustomerModal.classList.remove("flex");

    selectedCustomerId = null;

}


// Cancel Delete
cancelDeleteCustomerBtn.addEventListener("click", closeDeleteCustomerModal);

// Close when clicking outside
deleteCustomerModal.addEventListener("click", function (event) {

    if (event.target === deleteCustomerModal) {
        closeDeleteCustomerModal();
    }

});


/* ======================================
   LOAD CUSTOMERS FROM API
====================================== */

async function loadCustomers() {

    try {

        customerTableBody.innerHTML = `
            <tr>
                <td colspan="7" class="py-8 text-center text-slate-400">
                    Loading customers...
                </td>
            </tr>
        `;

        const response = await fetch(API_URL);

        if (!response.ok) {
            throw new Error(`Request failed (${response.status})`);
        }

        const data = await response.json();

        customers = data.map(mapCustomer);

        renderCustomers();

    }
    catch (error) {

        console.error("Load Customers Error:", error);

        customers = [];

        renderCustomers();

        showToast("Failed to load customers. " + error.message);

    }

}


/* ======================================
   RENDER CUSTOMERS
====================================== */

function renderCustomers() {

    if (!customerTableBody) return;

    const searchTerm = customerSearchInput.value.toLowerCase().trim();

    const filteredCustomers = customers.filter(customer => {

        return (
            customer.name.toLowerCase().includes(searchTerm) ||
            customer.phone.toLowerCase().includes(searchTerm) ||
            customer.email.toLowerCase().includes(searchTerm)
        );

    });

    customerTableBody.innerHTML = "";

    filteredCustomers.forEach(customer => {

        const row = document.createElement("tr");

        row.className = "hover:bg-white/[0.04] transition";

        row.innerHTML = `
            <td class="py-3.5 px-4 sm:px-5 text-slate-400 tabular-nums">
                ${customer.id}
            </td>

            <td class="py-3.5 px-4 font-medium text-white">
                ${escapeHtml(customer.name)}
            </td>

            <td class="py-3.5 px-4 text-slate-300">
                ${escapeHtml(customer.phone)}
            </td>

            <td class="py-3.5 px-4 text-slate-400">
                ${escapeHtml(customer.email || "-")}
            </td>

            <td class="py-3.5 px-4 text-slate-400">
                ${escapeHtml(customer.address || "-")}
            </td>

            <td class="py-3.5 px-4 sm:px-5 text-right font-medium text-white tabular-nums">
                ${formatPrice(customer.openingBalance)}
            </td>

            <td class="py-3.5 px-4 sm:px-5">
                <div class="flex items-center justify-center gap-2">

                    <button
                        type="button"
                        data-edit-id="${customer.id}"
                        class="p-2 rounded-lg bg-sky-500/10 border border-sky-400/20 text-sky-300 hover:bg-sky-500/20 transition"
                        title="Edit Customer"
                        aria-label="Edit Customer">
                        <i data-lucide="pencil" class="w-4 h-4"></i>
                    </button>

                    <button
                        type="button"
                        data-delete-id="${customer.id}"
                        class="p-2 rounded-lg bg-rose-500/10 border border-rose-400/20 text-rose-300 hover:bg-rose-500/20 transition"
                        title="Delete Customer"
                        aria-label="Delete Customer">
                        <i data-lucide="trash-2" class="w-4 h-4"></i>
                    </button>

                </div>
            </td>
        `;

        customerTableBody.appendChild(row);

    });

    customerEmptyState.classList.toggle(
        "hidden",
        filteredCustomers.length !== 0
    );

    if (window.lucide) {
        lucide.createIcons();
    }

}


/* ======================================
   TABLE ACTIONS
====================================== */

customerTableBody.addEventListener("click", function (event) {

    const editButton = event.target.closest("[data-edit-id]");

    if (editButton) {

        openEditCustomerModal(editButton.dataset.editId);

        return;

    }

    const deleteButton = event.target.closest("[data-delete-id]");

    if (deleteButton) {

        openDeleteCustomerModal(deleteButton.dataset.deleteId);

    }

});


/* ======================================
   ADD / UPDATE CUSTOMER API
====================================== */

customerForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const id = Number(editCustomerId.value);

    const customerData = {

        id: id || 0,

        name: customerName.value.trim(),

        phone: customerPhone.value.trim(),

        email: customerEmail.value.trim() || null,

        address: customerAddress.value.trim() || null,

        openingBalance: Number(customerOpeningBalance.value || 0)

    };


    if (!customerData.name || !customerData.phone) {

        showToast("Customer name and phone are required.");

        return;

    }


    if (!Number.isFinite(customerData.openingBalance)) {

        showToast("Please enter a valid opening balance.");

        return;

    }


    const isEditing = Boolean(id);

    try {

        saveCustomerBtn.disabled = true;

        saveCustomerBtn.textContent = isEditing
            ? "Updating..."
            : "Saving...";


        const response = await fetch(
            isEditing ? `${API_URL}/${id}` : API_URL,
            {
                method: isEditing ? "PUT" : "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(customerData)
            }
        );


        if (!response.ok) {

            const errorText = await response.text();

            throw new Error(
                errorText || `Request failed (${response.status})`
            );

        }


        closeCustomerModal();

        await loadCustomers();

        showToast(
            isEditing
                ? "Customer updated successfully!"
                : "Customer added successfully!"
        );

    }
    catch (error) {

        console.error("Save Customer Error:", error);

        showToast("Failed to save customer. " + error.message);

    }
    finally {

        saveCustomerBtn.disabled = false;

        saveCustomerBtn.innerHTML = `
            <i data-lucide="save" class="w-4 h-4"></i>
            Save Customer
        `;

        if (window.lucide) {
            lucide.createIcons();
        }

    }

});


/* ======================================
   DELETE CUSTOMER - DELETE API
====================================== */

confirmDeleteCustomerBtn.addEventListener("click", async function () {

    if (!selectedCustomerId) {
        showToast("Please select a customer.");
        return;
    }

    const id = selectedCustomerId;

    try {

        confirmDeleteCustomerBtn.disabled = true;
        confirmDeleteCustomerBtn.textContent = "Deleting...";


        const response = await fetch(`${API_URL}/${id}`, {

            method: "DELETE"

        });


        if (!response.ok) {

            const errorText = await response.text();

            throw new Error(
                errorText || `Request failed (${response.status})`
            );

        }


        closeDeleteCustomerModal();

        await loadCustomers();

        showToast("Customer deleted successfully!");

    }
    catch (error) {

        console.error("Delete Customer Error:", error);

        showToast("Failed to delete customer. " + error.message);

    }
    finally {

        confirmDeleteCustomerBtn.disabled = false;

        confirmDeleteCustomerBtn.innerHTML = `
            <i data-lucide="trash-2" class="w-4 h-4"></i>
            Delete
        `;

        if (window.lucide) {
            lucide.createIcons();
        }

    }

});


/* ======================================
   EVENT LISTENERS
====================================== */

customerSearchInput.addEventListener("input", renderCustomers);


// Escape key closes modals
document.addEventListener("keydown", function (event) {

    if (event.key !== "Escape") return;

    if (!customerModal.classList.contains("hidden")) {
        closeCustomerModal();
    }

    if (!deleteCustomerModal.classList.contains("hidden")) {
        closeDeleteCustomerModal();
    }

});


/* ======================================
   INITIALIZE CUSTOMERS PAGE
====================================== */

document.addEventListener("DOMContentLoaded", () => {

    loadCustomers();

});
