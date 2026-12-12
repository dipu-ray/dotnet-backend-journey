
/* ======================================
   PRODUCTS MANAGEMENT - API INTEGRATION
====================================== */

// Backend API
const API_URL = "https://localhost:7212/api/Products";

// Products from database
let products = [];

let pendingDeleteId = null;


/* ======================================
   DOM ELEMENTS
====================================== */

const productTableBody = document.getElementById("productTableBody");
const productCountBadge = document.getElementById("productCountBadge");
const emptyState = document.getElementById("emptyState");

const searchInput = document.getElementById("searchInput");
const stockFilter = document.getElementById("stockFilter");

const productModal = document.getElementById("productModal");
const productForm = document.getElementById("productForm");

const modalTitle = document.getElementById("modalTitle");
const editProductId = document.getElementById("editProductId");

const prodName = document.getElementById("prodName");
const prodCode = document.getElementById("prodCode");
const prodStock = document.getElementById("prodStock");
const prodPurchase = document.getElementById("prodPurchase");
const prodSelling = document.getElementById("prodSelling");

const deleteModal = document.getElementById("deleteModal");
const deleteModalDesc = document.getElementById("deleteModalDesc");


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


// Convert backend Product object to frontend format
function mapProduct(product) {
    return {
        id: Number(product.id),
        name: product.name ?? "",
        code: product.productCode ?? "",
        purchase: Number(product.purchasePrice ?? 0),
        selling: Number(product.sellingPrice ?? 0),
        stock: Number(product.stockQuantity ?? 0),

        // Preserve backend fields
        categoryId: product.categoryId ?? 1,
        description: product.description ?? null,
        isActive: product.isActive ?? true
    };
}


// Show API errors
async function handleApiError(response) {
    let message = `Request failed (${response.status})`;

    try {
        const errorData = await response.json();

        if (errorData.title) {
            message = errorData.title;
        }
        else if (errorData.message) {
            message = errorData.message;
        }
    }
    catch {
        // Keep default error message
    }

    throw new Error(message);
}


/* ======================================
   LOAD PRODUCTS FROM API
====================================== */

async function loadProducts() {

    try {

        productTableBody.innerHTML = `
            <tr>
                <td colspan="8" class="py-8 text-center text-slate-400">
                    Loading products...
                </td>
            </tr>
        `;

        const response = await fetch(API_URL);

        if (!response.ok) {
            await handleApiError(response);
        }

        const data = await response.json();

        products = data.map(mapProduct);

        renderProducts();

    }
    catch (error) {

        console.error("Load Products Error:", error);

        products = [];

        renderProducts();

        showToast("Failed to load products. " + error.message);

    }

}


/* ======================================
   UPDATE PRODUCT KPIs
====================================== */

function updateKPIs() {

    const totalProducts = products.length;

    const totalStock = products.reduce(
        (total, product) => total + Number(product.stock),
        0
    );

    const lowStock = products.filter(
        product => Number(product.stock) <= 15
    ).length;

    let totalMargin = 0;

    if (totalProducts > 0) {

        totalMargin = products.reduce((total, product) => {

            const purchase = Number(product.purchase);
            const selling = Number(product.selling);

            const margin = purchase > 0
                ? ((selling - purchase) / purchase) * 100
                : 0;

            return total + margin;

        }, 0) / totalProducts;

    }

    document.getElementById("kpiTotalProducts").textContent = totalProducts;

    document.getElementById("kpiTotalStock").textContent = totalStock;

    document.getElementById("kpiAvgMargin").textContent =
        totalMargin.toFixed(1) + "%";

    document.getElementById("kpiLowStock").textContent = lowStock;

}


/* ======================================
   RENDER PRODUCTS
====================================== */

function renderProducts() {

    if (!productTableBody) return;

    const searchTerm = searchInput.value.toLowerCase().trim();
    const filterValue = stockFilter.value;

    const filteredProducts = products.filter(product => {

        const matchesSearch =
            product.name.toLowerCase().includes(searchTerm) ||
            product.code.toLowerCase().includes(searchTerm);

        const stock = Number(product.stock);

        let matchesStock = true;

        if (filterValue === "low") {
            matchesStock = stock <= 15;
        }
        else if (filterValue === "healthy") {
            matchesStock = stock > 15;
        }

        return matchesSearch && matchesStock;

    });

    productTableBody.innerHTML = "";

    filteredProducts.forEach(product => {

        const purchase = Number(product.purchase);
        const selling = Number(product.selling);
        const stock = Number(product.stock);

        const margin = purchase > 0
            ? ((selling - purchase) / purchase) * 100
            : 0;

        const stockClass = stock <= 15
            ? "text-amber-300"
            : "text-emerald-300";

        const row = document.createElement("tr");

        row.className = "hover:bg-white/[0.04] transition";

        row.innerHTML = `
            <td class="py-3.5 px-4 sm:px-5 text-slate-400 tabular-nums">
                ${product.id}
            </td>

            <td class="py-3.5 px-4 font-medium text-white">
                ${escapeHtml(product.name)}
            </td>

            <td class="py-3.5 px-4 font-mono text-xs text-sky-300">
                ${escapeHtml(product.code)}
            </td>

            <td class="py-3.5 px-4 text-slate-300 tabular-nums">
                ${formatPrice(purchase)}
            </td>

            <td class="py-3.5 px-4 text-white font-medium tabular-nums">
                ${formatPrice(selling)}
            </td>

            <td class="py-3.5 px-4 text-emerald-300 tabular-nums">
                ${margin.toFixed(1)}%
            </td>

            <td class="py-3.5 px-4 font-semibold ${stockClass} tabular-nums">
                ${stock}
            </td>

            <td class="py-3.5 px-4 sm:px-5 text-right whitespace-nowrap">

                <button onclick="openEditModal(${product.id})"
                    class="p-2 rounded-lg bg-sky-500/10 border border-sky-400/20 text-sky-300 hover:bg-sky-500/20 transition"
                    title="Edit Product">
                    <i data-lucide="pencil" class="w-4 h-4"></i>
                </button>

                <button onclick="openDeleteModal(${product.id})"
                    class="p-2 rounded-lg bg-rose-500/10 border border-rose-400/20 text-rose-300 hover:bg-rose-500/20 transition"
                    title="Delete Product">
                    <i data-lucide="trash-2" class="w-4 h-4"></i>
                </button>

            </td>
        `;

        productTableBody.appendChild(row);

    });

    productCountBadge.textContent =
        filteredProducts.length + " items";

    emptyState.classList.toggle(
        "hidden",
        filteredProducts.length !== 0
    );

    updateKPIs();

    if (window.lucide) {
        lucide.createIcons();
    }

}


/* ======================================
   OPEN ADD PRODUCT MODAL
====================================== */

function openAddModal() {

    productForm.reset();

    editProductId.value = "";

    modalTitle.textContent = "Add Product";

    productModal.classList.remove("hidden");
    productModal.classList.add("flex");

}


/* ======================================
   OPEN EDIT PRODUCT MODAL
====================================== */

window.openEditModal = function (id) {

    const product = products.find(
        item => item.id === Number(id)
    );

    if (!product) return;

    editProductId.value = product.id;

    prodName.value = product.name;
    prodCode.value = product.code;
    prodStock.value = product.stock;
    prodPurchase.value = product.purchase;
    prodSelling.value = product.selling;

    modalTitle.textContent = "Edit Product";

    productModal.classList.remove("hidden");
    productModal.classList.add("flex");

};


/* ======================================
   CLOSE PRODUCT MODAL
====================================== */

function closeProductModal() {

    productModal.classList.add("hidden");
    productModal.classList.remove("flex");

    productForm.reset();

    editProductId.value = "";

}


/* ======================================
   SAVE PRODUCT - POST / PUT API
====================================== */

productForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const id = editProductId.value;

    const existingProduct = id
        ? products.find(item => item.id === Number(id))
        : null;

    // Backend Product model
    const productData = {
        id: id ? Number(id) : 0,

        name: prodName.value.trim(),

        productCode: prodCode.value.trim(),

        categoryId: existingProduct
            ? existingProduct.categoryId
            : 1,

        purchasePrice: Number(prodPurchase.value),

        sellingPrice: Number(prodSelling.value),

        stockQuantity: Number(prodStock.value),

        description: existingProduct
            ? existingProduct.description
            : null,

        isActive: existingProduct
            ? existingProduct.isActive
            : true
    };

    try {

        const url = id
            ? `${API_URL}/${id}`
            : API_URL;

        const method = id ? "PUT" : "POST";

        const response = await fetch(url, {
            method: method,
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(productData)
        });

        if (!response.ok) {
            await handleApiError(response);
        }

        closeProductModal();

        await loadProducts();

        showToast(
            id
                ? "Product updated successfully!"
                : "Product added successfully!"
        );

    }
    catch (error) {

        console.error("Save Product Error:", error);

        showToast("Failed to save product. " + error.message);

    }

});


/* ======================================
   DELETE PRODUCT MODAL
====================================== */

window.openDeleteModal = function (id) {

    const product = products.find(
        item => item.id === Number(id)
    );

    if (!product) return;

    pendingDeleteId = Number(id);

    deleteModalDesc.textContent =
        `Are you sure you want to delete "${product.name}"?`;

    deleteModal.classList.remove("hidden");
    deleteModal.classList.add("flex");

};


function closeDeleteModal() {

    deleteModal.classList.add("hidden");
    deleteModal.classList.remove("flex");

    pendingDeleteId = null;

}


/* ======================================
   CONFIRM DELETE PRODUCT - DELETE API
====================================== */

async function confirmDelete() {

    if (pendingDeleteId === null) return;

    const id = pendingDeleteId;

    try {

        const response = await fetch(`${API_URL}/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            await handleApiError(response);
        }

        closeDeleteModal();

        await loadProducts();

        showToast("Product deleted successfully!");

    }
    catch (error) {

        console.error("Delete Product Error:", error);

        showToast("Failed to delete product. " + error.message);

    }

}


/* ======================================
   EVENT LISTENERS
====================================== */

document.getElementById("openAddModalBtn")
    .addEventListener("click", openAddModal);

document.getElementById("closeModalBtn")
    .addEventListener("click", closeProductModal);

document.getElementById("cancelModalBtn")
    .addEventListener("click", closeProductModal);

document.getElementById("cancelDeleteBtn")
    .addEventListener("click", closeDeleteModal);

document.getElementById("confirmDeleteBtn")
    .addEventListener("click", confirmDelete);

searchInput.addEventListener("input", renderProducts);

stockFilter.addEventListener("change", renderProducts);


/* ======================================
   INITIALIZE PRODUCTS PAGE
====================================== */

document.addEventListener("DOMContentLoaded", () => {
    loadProducts();
});
