
/* ======================================
   SALES MODULE - API CONFIGURATION
====================================== */

const SALES_API = "https://localhost:7212/api/Sales";
const CUSTOMERS_API = "https://localhost:7212/api/Customers";
const PRODUCTS_API = "https://localhost:7212/api/Products";

/* ======================================
   DOM ELEMENTS
====================================== */

const salesTableBody = document.getElementById("salesTableBody");
const salesEmptyState = document.getElementById("salesEmptyState");
const salesSearchInput = document.getElementById("salesSearchInput");

// Pagination Elements
const salesPagination = document.getElementById("salesPagination");
const salesPaginationInfo = document.getElementById("salesPaginationInfo");
const salesPageSize = document.getElementById("salesPageSize");
const salesPrevBtn = document.getElementById("salesPrevBtn");
const salesNextBtn = document.getElementById("salesNextBtn");
const salesPageButtons = document.getElementById("salesPageButtons");

const saleModal = document.getElementById("saleModal");
const saleForm = document.getElementById("saleForm");

const addSaleBtn = document.getElementById("addSaleBtn");
const closeSaleModalBtn = document.getElementById("closeSaleModalBtn");
const cancelSaleBtn = document.getElementById("cancelSaleBtn");

const saleCustomer = document.getElementById("saleCustomer");
const saleDate = document.getElementById("saleDate");
const saleInvoiceNumber = document.getElementById("saleInvoiceNumber");
const saleDiscount = document.getElementById("saleDiscount");
const saleNotes = document.getElementById("saleNotes");

const addSaleItemBtn = document.getElementById("addSaleItemBtn");
const saleItemsContainer = document.getElementById("saleItemsContainer");

const saleSubtotal = document.getElementById("saleSubtotal");
const saleDiscountDisplay = document.getElementById("saleDiscountDisplay");
const saleNetAmount = document.getElementById("saleNetAmount");

const saveSaleBtn = document.getElementById("saveSaleBtn");

/* ======================================
   SALE DETAILS DOM ELEMENTS
====================================== */

const saleDetailsModal = document.getElementById("saleDetailsModal");

const closeSaleDetailsBtn = document.getElementById("closeSaleDetailsBtn");
const closeSaleDetailsFooterBtn = document.getElementById("closeSaleDetailsFooterBtn");
const printSaleInvoiceBtn = document.getElementById("printSaleInvoiceBtn");

const detailInvoiceNumber = document.getElementById("detailInvoiceNumber");
const detailSaleDate = document.getElementById("detailSaleDate");
const detailCustomerName = document.getElementById("detailCustomerName");
const detailSaleNotes = document.getElementById("detailSaleNotes");

const saleDetailsItemsBody = document.getElementById("saleDetailsItemsBody");

const detailSubtotal = document.getElementById("detailSubtotal");
const detailDiscount = document.getElementById("detailDiscount");
const detailNetAmount = document.getElementById("detailNetAmount");

/* ======================================
   DATA STORAGE
====================================== */

let salesData = [];
let customersData = [];
let productsData = [];

let currentSaleDetails = null;

// Pagination State
let filteredSalesData = [];
let currentSalesPage = 1;
let salesPageSizeValue = 10;

/* ======================================
   HELPER FUNCTIONS
====================================== */

function formatSaleCurrency(amount) {
    return Number(amount || 0).toFixed(2);
}

function escapeSaleHTML(value) {
    return String(value ?? "").replace(/[&<>"']/g, character => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[character]);
}

function getLocalDate() {
    const date = new Date();

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
}

function generateInvoiceNumber() {
    const now = new Date();

    const timestamp =
        now.getFullYear().toString() +
        String(now.getMonth() + 1).padStart(2, "0") +
        String(now.getDate()).padStart(2, "0") +
        String(now.getHours()).padStart(2, "0") +
        String(now.getMinutes()).padStart(2, "0") +
        String(now.getSeconds()).padStart(2, "0");

    return `INV-${timestamp}`;
}

function formatSaleDate(dateValue) {
    if (!dateValue) return "N/A";

    const date = new Date(dateValue);

    if (Number.isNaN(date.getTime())) return "N/A";

    return date.toLocaleDateString("en-GB", {
        day: "2-digit",
        month: "short",
        year: "numeric"
    });
}

function showSaleToast(message) {
    if (typeof showToast === "function") {
        showToast(message);
    } else {
        alert(message);
    }
}

/* ======================================
   INITIALIZE SALES MODULE
====================================== */

document.addEventListener("DOMContentLoaded", () => {

    loadSales();
    loadCustomers();
    loadProducts();

    initializeSalesPagination();

    if (window.lucide) {
        lucide.createIcons();
    }
});

/* ======================================
   LOAD SALES FROM API
====================================== */

async function loadSales() {

    try {
        const response = await fetch(SALES_API);

        if (!response.ok) {
            throw new Error("Failed to load sales.");
        }

        salesData = await response.json();

        // Apply current search and refresh pagination
        applySalesSearch();

    } catch (error) {
        console.error("Sales Loading Error:", error);

        showSaleToast("Unable to load sales records.");
    }
}

/* ======================================
   LOAD CUSTOMERS FROM API
====================================== */

async function loadCustomers() {

    try {
        const response = await fetch(CUSTOMERS_API);

        if (!response.ok) {
            throw new Error("Failed to load customers.");
        }

        customersData = await response.json();

        if (!saleCustomer) return;

        saleCustomer.innerHTML = `
            <option value="">Select Customer</option>
        `;

        customersData.forEach(customer => {

            const option = document.createElement("option");

            option.value = customer.id;
            option.textContent = customer.name;

            saleCustomer.appendChild(option);
        });

    } catch (error) {
        console.error("Customer Loading Error:", error);

        showSaleToast("Unable to load customers.");
    }
}

/* ======================================
   LOAD PRODUCTS FROM API
====================================== */

async function loadProducts() {

    try {
        const response = await fetch(PRODUCTS_API);

        if (!response.ok) {
            throw new Error("Failed to load products.");
        }

        productsData = await response.json();

    } catch (error) {
        console.error("Product Loading Error:", error);

        showSaleToast("Unable to load products.");
    }
}

/* ======================================
   INITIALIZE SALES PAGINATION
====================================== */

function initializeSalesPagination() {

    if (salesPageSize) {

        salesPageSizeValue = Number(salesPageSize.value) || 10;

        salesPageSize.addEventListener("change", () => {

            salesPageSizeValue = Number(salesPageSize.value) || 10;

            currentSalesPage = 1;

            renderSales(filteredSalesData);
        });
    }

    salesPrevBtn?.addEventListener("click", () => {

        if (currentSalesPage > 1) {

            currentSalesPage--;

            renderSales(filteredSalesData);
        }
    });

    salesNextBtn?.addEventListener("click", () => {

        const totalPages = Math.ceil(
            filteredSalesData.length / salesPageSizeValue
        );

        if (currentSalesPage < totalPages) {

            currentSalesPage++;

            renderSales(filteredSalesData);
        }
    });
}

/* ======================================
   RENDER SALES TABLE
====================================== */

function renderSales(sales) {

    if (!salesTableBody || !salesEmptyState) return;

    // Keep filtered data available for pagination
    filteredSalesData = Array.isArray(sales) ? sales : [];

    salesTableBody.innerHTML = "";

    const totalRecords = filteredSalesData.length;

    // No records found
    if (totalRecords === 0) {

        salesEmptyState.classList.remove("hidden");

        if (salesPagination) {
            salesPagination.classList.add("hidden");
        }

        if (salesPaginationInfo) {
            salesPaginationInfo.textContent = "Showing 0 to 0 of 0 records";
        }

        if (salesPageButtons) {
            salesPageButtons.innerHTML = "";
        }

        return;
    }

    salesEmptyState.classList.add("hidden");

    // Calculate total pages
    const totalPages = Math.ceil(
        totalRecords / salesPageSizeValue
    );

    // Keep current page within valid range
    if (currentSalesPage > totalPages) {
        currentSalesPage = totalPages;
    }

    if (currentSalesPage < 1) {
        currentSalesPage = 1;
    }

    // Calculate records for current page
    const startIndex =
        (currentSalesPage - 1) * salesPageSizeValue;

    const endIndex = Math.min(
        startIndex + salesPageSizeValue,
        totalRecords
    );

    const currentPageSales = filteredSalesData.slice(
        startIndex,
        endIndex
    );

    // Render current page records
    currentPageSales.forEach(sale => {

        const row = document.createElement("tr");

        const formattedDate = formatSaleDate(sale.saleDate);

        row.innerHTML = `
            <td class="py-3.5 px-4 sm:px-5 text-slate-400">
                ${escapeSaleHTML(sale.id)}
            </td>

            <td class="py-3.5 px-4 font-medium text-white whitespace-nowrap">
                ${escapeSaleHTML(sale.invoiceNumber)}
            </td>

            <td class="py-3.5 px-4 text-slate-300">
                ${escapeSaleHTML(sale.customerName)}
            </td>

            <td class="py-3.5 px-4 text-slate-400 whitespace-nowrap">
                ${formattedDate}
            </td>

            <td class="py-3.5 px-4 text-slate-300 whitespace-nowrap">
                ${formatSaleCurrency(sale.totalAmount)}
            </td>

            <td class="py-3.5 px-4 text-rose-300 whitespace-nowrap">
                ${formatSaleCurrency(sale.discount)}
            </td>

            <td class="py-3.5 px-4 text-emerald-300 font-semibold whitespace-nowrap">
                ${formatSaleCurrency(sale.netAmount)}
            </td>

            <td class="py-3.5 px-4 sm:px-5 text-right whitespace-nowrap">

                <button
                    type="button"
                    class="view-sale-btn inline-flex items-center gap-1.5 px-3 py-2 rounded-lg bg-sky-500/10 hover:bg-sky-500/20 border border-sky-400/20 text-sky-300 text-xs font-medium transition"
                    data-sale-id="${escapeSaleHTML(sale.id)}"
                >
                    <i data-lucide="eye" class="w-3.5 h-3.5"></i>
                    View
                </button>

            </td>
        `;

        salesTableBody.appendChild(row);
    });

    // Update pagination controls
    renderSalesPagination(totalRecords, totalPages, startIndex, endIndex);

    if (window.lucide) {
        lucide.createIcons();
    }
}

/* ======================================
   RENDER SALES PAGINATION
====================================== */

function renderSalesPagination(
    totalRecords,
    totalPages,
    startIndex,
    endIndex
) {

    if (!salesPagination) return;

    salesPagination.classList.remove("hidden");

    // Pagination information
    if (salesPaginationInfo) {

        salesPaginationInfo.textContent =
            `Showing ${startIndex + 1} to ${endIndex} of ${totalRecords} records`;
    }

    // Previous button state
    if (salesPrevBtn) {
        salesPrevBtn.disabled = currentSalesPage === 1;
    }

    // Next button state
    if (salesNextBtn) {
        salesNextBtn.disabled = currentSalesPage === totalPages;
    }

    // Generate page buttons
    if (salesPageButtons) {

        salesPageButtons.innerHTML = "";

        const pages = getSalesPageNumbers(
            currentSalesPage,
            totalPages
        );

        pages.forEach(page => {

            // Ellipsis
            if (page === "...") {

                const dots = document.createElement("span");

                dots.className =
                    "px-2 py-2 text-xs text-slate-400";

                dots.textContent = "...";

                salesPageButtons.appendChild(dots);

                return;
            }

            // Page button
            const button = document.createElement("button");

            button.type = "button";

            button.textContent = page;

            button.className =
                "min-w-9 h-9 px-3 rounded-lg border text-xs font-medium transition";

            if (page === currentSalesPage) {

                button.classList.add(
                    "liquid-pill-active",
                    "text-white",
                    "border-transparent"
                );

            } else {

                button.classList.add(
                    "bg-white/5",
                    "hover:bg-white/10",
                    "border-white/10",
                    "text-slate-300"
                );
            }

            button.addEventListener("click", () => {

                currentSalesPage = page;

                renderSales(filteredSalesData);
            });

            salesPageButtons.appendChild(button);
        });
    }
}

/* ======================================
   GENERATE PAGE NUMBERS
====================================== */

function getSalesPageNumbers(currentPage, totalPages) {

    const pages = [];

    // Show all pages when total pages are small
    if (totalPages <= 5) {

        for (let i = 1; i <= totalPages; i++) {
            pages.push(i);
        }

        return pages;
    }

    // Always show first page
    pages.push(1);

    // Left ellipsis
    if (currentPage > 3) {
        pages.push("...");
    }

    // Middle pages
    const startPage = Math.max(2, currentPage - 1);

    const endPage = Math.min(
        totalPages - 1,
        currentPage + 1
    );

    for (let i = startPage; i <= endPage; i++) {

        if (!pages.includes(i)) {
            pages.push(i);
        }
    }

    // Right ellipsis
    if (currentPage < totalPages - 2) {
        pages.push("...");
    }

    // Always show last page
    pages.push(totalPages);

    return pages;
}

/* ======================================
   APPLY SALES SEARCH
====================================== */

function applySalesSearch() {

    const searchTerm = (
        salesSearchInput?.value || ""
    ).toLowerCase().trim();

    const filteredSales = salesData.filter(sale => {

        const invoiceNumber = String(
            sale.invoiceNumber || ""
        ).toLowerCase();

        const customerName = String(
            sale.customerName || ""
        ).toLowerCase();

        return invoiceNumber.includes(searchTerm) ||
            customerName.includes(searchTerm);
    });

    // Reset page after applying search
    currentSalesPage = 1;

    renderSales(filteredSales);
}

/* ======================================
   SEARCH SALES
====================================== */

if (salesSearchInput) {

    salesSearchInput.addEventListener("input", () => {

        applySalesSearch();
    });
}

/* ======================================
   VIEW SALE DETAILS - GET API
====================================== */

async function viewSaleDetails(saleId) {

    try {

        const response = await fetch(`${SALES_API}/${saleId}`);

        if (!response.ok) {
            throw new Error("Unable to load invoice details.");
        }

        const sale = await response.json();

        currentSaleDetails = sale;

        renderSaleDetails(sale);

        openSaleDetailsModal();

    } catch (error) {

        console.error("Sale Details Error:", error);

        showSaleToast(error.message || "Unable to load invoice details.");
    }
}

/* ======================================
   RENDER SALE DETAILS
====================================== */

function renderSaleDetails(sale) {

    if (!sale) return;

    detailInvoiceNumber.textContent =
        sale.invoiceNumber || "N/A";

    detailSaleDate.textContent =
        formatSaleDate(sale.saleDate);

    detailCustomerName.textContent =
        sale.customerName || "N/A";

    detailSaleNotes.textContent =
        sale.notes || "No notes";

    saleDetailsItemsBody.innerHTML = "";

    const items = sale.items || [];

    if (items.length === 0) {

        saleDetailsItemsBody.innerHTML = `
            <tr>
                <td colspan="5" class="p-5 text-center text-slate-400">
                    No products found in this invoice.
                </td>
            </tr>
        `;

    } else {

        items.forEach(item => {

            const row = document.createElement("tr");

            row.innerHTML = `
                <td class="p-3 font-medium">
                    ${escapeSaleHTML(item.productName)}
                </td>

                <td class="p-3 text-slate-400">
                    ${escapeSaleHTML(item.productCode)}
                </td>

                <td class="p-3 text-right">
                    ${formatSaleCurrency(item.quantity)}
                </td>

                <td class="p-3 text-right whitespace-nowrap">
                    ${formatSaleCurrency(item.unitPrice)}
                </td>

                <td class="p-3 text-right font-semibold text-emerald-300 whitespace-nowrap">
                    ${formatSaleCurrency(item.totalPrice)}
                </td>
            `;

            saleDetailsItemsBody.appendChild(row);
        });
    }

    detailSubtotal.textContent =
        `৳${formatSaleCurrency(sale.totalAmount)}`;

    detailDiscount.textContent =
        `৳${formatSaleCurrency(sale.discount)}`;

    detailNetAmount.textContent =
        `৳${formatSaleCurrency(sale.netAmount)}`;
}

/* ======================================
   OPEN SALE DETAILS MODAL
====================================== */

function openSaleDetailsModal() {

    if (!saleDetailsModal) return;

    saleDetailsModal.classList.remove("hidden");
    saleDetailsModal.classList.add("flex");

    if (window.lucide) {
        lucide.createIcons();
    }
}

/* ======================================
   CLOSE SALE DETAILS MODAL
====================================== */

function closeSaleDetailsModal() {

    if (!saleDetailsModal) return;

    saleDetailsModal.classList.add("hidden");
    saleDetailsModal.classList.remove("flex");
}

closeSaleDetailsBtn?.addEventListener(
    "click",
    closeSaleDetailsModal
);

closeSaleDetailsFooterBtn?.addEventListener(
    "click",
    closeSaleDetailsModal
);

/* ======================================
   SALES TABLE VIEW BUTTON EVENT
====================================== */

salesTableBody?.addEventListener("click", event => {

    const viewButton = event.target.closest(".view-sale-btn");

    if (!viewButton) return;

    const saleId = Number(viewButton.dataset.saleId);

    if (!saleId) return;

    viewSaleDetails(saleId);
});

/* ======================================
   PRINT SALE INVOICE
====================================== */

function printSaleInvoice() {

    if (!currentSaleDetails) {
        showSaleToast("No invoice selected.");
        return;
    }

    const sale = currentSaleDetails;

    const printWindow = window.open(
        "",
        "_blank",
        "width=900,height=700"
    );

    if (!printWindow) {
        showSaleToast("Please allow pop-ups to print the invoice.");
        return;
    }

    const items = sale.items || [];

    const productRows = items.map((item, index) => `
        <tr>
            <td>${index + 1}</td>
            <td>${escapeSaleHTML(item.productName)}</td>
            <td>${escapeSaleHTML(item.productCode)}</td>
            <td class="number">${formatSaleCurrency(item.quantity)}</td>
            <td class="number">৳${formatSaleCurrency(item.unitPrice)}</td>
            <td class="number">৳${formatSaleCurrency(item.totalPrice)}</td>
        </tr>
    `).join("");

    const invoiceHTML = `
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">

            <title>Invoice - ${escapeSaleHTML(sale.invoiceNumber)}</title>

            <style>

                * {
                    box-sizing: border-box;
                }

                body {
                    font-family: Arial, sans-serif;
                    color: #1e293b;
                    margin: 0;
                    padding: 35px;
                    background: #ffffff;
                }

                .invoice {
                    max-width: 850px;
                    margin: auto;
                }

                .header {
                    display: flex;
                    justify-content: space-between;
                    align-items: flex-start;
                    border-bottom: 2px solid #2563eb;
                    padding-bottom: 20px;
                    margin-bottom: 30px;
                }

                .brand h1 {
                    margin: 0;
                    font-size: 27px;
                    color: #1e3a8a;
                }

                .brand p {
                    color: #64748b;
                    font-size: 13px;
                }

                .invoice-title {
                    text-align: right;
                }

                .invoice-title h2 {
                    margin: 0;
                    font-size: 25px;
                    color: #2563eb;
                }

                .invoice-title p {
                    font-size: 13px;
                    color: #64748b;
                }

                .info {
                    display: grid;
                    grid-template-columns: 1fr 1fr;
                    gap: 20px;
                    margin-bottom: 30px;
                }

                .info-box {
                    background: #f8fafc;
                    padding: 15px;
                    border-radius: 8px;
                }

                .info-box h3 {
                    margin: 0 0 12px;
                    font-size: 14px;
                    color: #64748b;
                    text-transform: uppercase;
                }

                .info-box p {
                    margin: 6px 0;
                    font-size: 14px;
                }

                table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-top: 15px;
                }

                th {
                    background: #eff6ff;
                    color: #1e40af;
                    font-size: 12px;
                    text-align: left;
                    padding: 12px 10px;
                }

                td {
                    padding: 12px 10px;
                    border-bottom: 1px solid #e2e8f0;
                    font-size: 13px;
                }

                .number {
                    text-align: right;
                    white-space: nowrap;
                }

                .summary {
                    width: 320px;
                    max-width: 100%;
                    margin: 25px 0 0 auto;
                }

                .summary-row {
                    display: flex;
                    justify-content: space-between;
                    padding: 9px 0;
                    font-size: 14px;
                    border-bottom: 1px solid #e2e8f0;
                }

                .summary-row.total {
                    font-size: 18px;
                    font-weight: bold;
                    color: #1d4ed8;
                    border-bottom: 2px solid #2563eb;
                    padding-top: 15px;
                }

                .notes {
                    margin-top: 30px;
                    padding: 15px;
                    background: #f8fafc;
                    border-radius: 8px;
                    font-size: 13px;
                }

                .footer {
                    margin-top: 45px;
                    padding-top: 15px;
                    border-top: 1px solid #e2e8f0;
                    text-align: center;
                    font-size: 12px;
                    color: #64748b;
                }

                @media print {
                    body {
                        padding: 10px;
                    }

                    .no-print {
                        display: none !important;
                    }

                    @page {
                        margin: 15mm;
                    }
                }

            </style>
        </head>

        <body>

            <div class="invoice">

                <div class="header">

                    <div class="brand">
                        <h1>Sales Management</h1>
                        <p>Inventory &amp; Commerce Suite</p>
                    </div>

                    <div class="invoice-title">
                        <h2>INVOICE</h2>
                        <p>${escapeSaleHTML(sale.invoiceNumber)}</p>
                    </div>

                </div>

                <div class="info">

                    <div class="info-box">
                        <h3>Customer Information</h3>

                        <p>
                            <strong>Name:</strong>
                            ${escapeSaleHTML(sale.customerName)}
                        </p>

                    </div>

                    <div class="info-box">
                        <h3>Invoice Information</h3>

                        <p>
                            <strong>Invoice:</strong>
                            ${escapeSaleHTML(sale.invoiceNumber)}
                        </p>

                        <p>
                            <strong>Date:</strong>
                            ${formatSaleDate(sale.saleDate)}
                        </p>

                    </div>

                </div>

                <h3>Product Details</h3>

                <table>

                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Product</th>
                            <th>Code</th>
                            <th class="number">Quantity</th>
                            <th class="number">Unit Price</th>
                            <th class="number">Total</th>
                        </tr>
                    </thead>

                    <tbody>
                        ${productRows}
                    </tbody>

                </table>

                <div class="summary">

                    <div class="summary-row">
                        <span>Subtotal</span>
                        <strong>৳${formatSaleCurrency(sale.totalAmount)}</strong>
                    </div>

                    <div class="summary-row">
                        <span>Discount</span>
                        <strong>৳${formatSaleCurrency(sale.discount)}</strong>
                    </div>

                    <div class="summary-row total">
                        <span>Net Amount</span>
                        <strong>৳${formatSaleCurrency(sale.netAmount)}</strong>
                    </div>

                </div>

                ${sale.notes ? `
                    <div class="notes">
                        <strong>Notes:</strong>
                        ${escapeSaleHTML(sale.notes)}
                    </div>
                ` : ""}

                <div class="footer">
                    Thank you for your business!
                    <br>
                    Generated by Sales Management System
                </div>

                <div class="no-print" style="text-align:center; margin-top:25px;">
                    <button onclick="window.print()"
                        style="padding:10px 25px; background:#2563eb; color:white; border:0; border-radius:6px; cursor:pointer;">
                        Print Invoice
                    </button>
                </div>

            </div>

        </body>
        </html>
    `;

    printWindow.document.open();
    printWindow.document.write(invoiceHTML);
    printWindow.document.close();

    printWindow.onload = () => {
        printWindow.focus();
        printWindow.print();
    };
}

printSaleInvoiceBtn?.addEventListener(
    "click",
    printSaleInvoice
);

/* ======================================
   OPEN SALE MODAL
====================================== */

function openSaleModal() {

    if (!saleModal) return;

    saleForm.reset();

    saleItemsContainer.innerHTML = "";

    saleDate.value = getLocalDate();

    saleInvoiceNumber.value = generateInvoiceNumber();

    saleDiscount.value = 0;

    addSaleItemRow();

    calculateSaleTotals();

    saleModal.classList.remove("hidden");
    saleModal.classList.add("flex");

    if (window.lucide) {
        lucide.createIcons();
    }
}

/* ======================================
   CLOSE SALE MODAL
====================================== */

function closeSaleModal() {

    if (!saleModal) return;

    saleModal.classList.add("hidden");
    saleModal.classList.remove("flex");
}

addSaleBtn?.addEventListener("click", openSaleModal);

closeSaleModalBtn?.addEventListener("click", closeSaleModal);

cancelSaleBtn?.addEventListener("click", closeSaleModal);

/* ======================================
   ADD PRODUCT ROW
====================================== */

function addSaleItemRow() {

    if (!saleItemsContainer) return;

    const row = document.createElement("div");

    row.className =
        "sale-item-row grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-12 gap-3 p-3 rounded-xl bg-white/[0.04] border border-white/10";

    const productOptions = productsData
        .filter(product => product.isActive !== false)
        .map(product => `
            <option value="${product.id}">
                ${escapeSaleHTML(product.name)}
                (${escapeSaleHTML(product.productCode)})
            </option>
        `)
        .join("");

    row.innerHTML = `
        <div class="sm:col-span-2 lg:col-span-4">

            <label class="block text-xs font-medium text-slate-300 mb-2">
                Product *
            </label>

            <select class="sale-product liquid-input w-full px-3 py-2.5 rounded-xl text-sm" required>
                <option value="">Select Product</option>
                ${productOptions}
            </select>

            <p class="sale-stock text-xs text-slate-400 mt-2">
                Available Stock: —
            </p>

        </div>

        <div class="lg:col-span-2">

            <label class="block text-xs font-medium text-slate-300 mb-2">
                Unit Price
            </label>

            <input
                type="number"
                class="sale-price liquid-input w-full px-3 py-2.5 rounded-xl text-sm opacity-80"
                value="0"
                readonly
            />

        </div>

        <div class="lg:col-span-2">

            <label class="block text-xs font-medium text-slate-300 mb-2">
                Quantity *
            </label>

            <input
                type="number"
                class="sale-quantity liquid-input w-full px-3 py-2.5 rounded-xl text-sm"
                value="1"
                min="0.01"
                step="0.01"
                required
            />

        </div>

        <div class="lg:col-span-3">

            <label class="block text-xs font-medium text-slate-300 mb-2">
                Total
            </label>

            <input
                type="text"
                class="sale-total liquid-input w-full px-3 py-2.5 rounded-xl text-sm text-emerald-300 font-semibold"
                value="0.00"
                readonly
            />

        </div>

        <div class="flex items-end justify-end lg:col-span-1">

            <button
                type="button"
                class="remove-sale-item w-full lg:w-10 h-10 rounded-xl bg-rose-500/10 hover:bg-rose-500/20 border border-rose-400/20 text-rose-300 flex items-center justify-center transition"
                title="Remove Product"
            >
                <i data-lucide="trash-2" class="w-4 h-4"></i>
            </button>

        </div>
    `;

    saleItemsContainer.appendChild(row);

    const productSelect = row.querySelector(".sale-product");
    const quantityInput = row.querySelector(".sale-quantity");
    const removeButton = row.querySelector(".remove-sale-item");

    productSelect.addEventListener("change", () => {
        updateSaleProductRow(row);
    });

    quantityInput.addEventListener("input", () => {
        updateSaleProductRow(row);
    });

    removeButton.addEventListener("click", () => {

        row.remove();

        if (saleItemsContainer.children.length === 0) {
            addSaleItemRow();
        }

        calculateSaleTotals();
    });

    if (window.lucide) {
        lucide.createIcons();
    }
}

/* ======================================
   ADD PRODUCT BUTTON
====================================== */

addSaleItemBtn?.addEventListener("click", () => {

    if (productsData.length === 0) {
        showSaleToast("No products available.");
        return;
    }

    addSaleItemRow();
});

/* ======================================
   UPDATE PRODUCT ROW
====================================== */

function updateSaleProductRow(row) {

    const productSelect = row.querySelector(".sale-product");
    const priceInput = row.querySelector(".sale-price");
    const quantityInput = row.querySelector(".sale-quantity");
    const totalInput = row.querySelector(".sale-total");
    const stockText = row.querySelector(".sale-stock");

    const productId = Number(productSelect.value);

    const product = productsData.find(
        item => item.id === productId
    );

    if (!product) {

        priceInput.value = "0";
        totalInput.value = "0.00";

        stockText.textContent = "Available Stock: —";

        calculateSaleTotals();
        return;
    }

    const price = Number(product.sellingPrice || 0);
    const stock = Number(product.stockQuantity || 0);
    const quantity = Number(quantityInput.value || 0);

    priceInput.value = price.toFixed(2);

    stockText.textContent = `Available Stock: ${stock}`;

    if (quantity > stock) {

        stockText.textContent =
            `Available Stock: ${stock} — Insufficient stock`;

        stockText.classList.remove("text-slate-400");
        stockText.classList.add("text-rose-300");

    } else {

        stockText.classList.remove("text-rose-300");
        stockText.classList.add("text-slate-400");
    }

    totalInput.value = (price * quantity).toFixed(2);

    calculateSaleTotals();
}

/* ======================================
   CALCULATE SALE TOTALS
====================================== */

function calculateSaleTotals() {

    let subtotal = 0;

    if (!saleItemsContainer) return;

    const rows = saleItemsContainer.querySelectorAll(".sale-item-row");

    rows.forEach(row => {

        const price = Number(
            row.querySelector(".sale-price").value || 0
        );

        const quantity = Number(
            row.querySelector(".sale-quantity").value || 0
        );

        const total = price * quantity;

        subtotal += total;

        row.querySelector(".sale-total").value =
            total.toFixed(2);
    });

    const discount = Math.max(
        0,
        Number(saleDiscount?.value || 0)
    );

    const netAmount = Math.max(0, subtotal - discount);

    saleSubtotal.textContent = formatSaleCurrency(subtotal);

    saleDiscountDisplay.textContent =
        formatSaleCurrency(discount);

    saleNetAmount.textContent =
        formatSaleCurrency(netAmount);
}

/* ======================================
   DISCOUNT CHANGE EVENT
====================================== */

saleDiscount?.addEventListener("input", calculateSaleTotals);

/* ======================================
   VALIDATE SALE FORM
====================================== */

function validateSaleForm() {

    const customerId = Number(saleCustomer.value);

    if (!customerId) {
        showSaleToast("Please select a customer.");
        saleCustomer.focus();
        return false;
    }

    if (!saleDate.value) {
        showSaleToast("Please select sale date.");
        saleDate.focus();
        return false;
    }

    const rows = saleItemsContainer.querySelectorAll(".sale-item-row");

    if (rows.length === 0) {
        showSaleToast("Please add at least one product.");
        return false;
    }

    for (const row of rows) {

        const productId = Number(
            row.querySelector(".sale-product").value
        );

        const quantity = Number(
            row.querySelector(".sale-quantity").value
        );

        const product = productsData.find(
            item => item.id === productId
        );

        if (!productId || !product) {
            showSaleToast("Please select a valid product.");
            return false;
        }

        if (!Number.isFinite(quantity) || quantity <= 0) {
            showSaleToast("Quantity must be greater than zero.");
            return false;
        }

        const stock = Number(product.stockQuantity || 0);

        if (quantity > stock) {
            showSaleToast(
                `Insufficient stock for ${product.name}. Available: ${stock}`
            );
            return false;
        }
    }

    const subtotal = Number(saleSubtotal.textContent || 0);
    const discount = Number(saleDiscount.value || 0);

    if (!Number.isFinite(discount) || discount < 0) {
        showSaleToast("Discount cannot be negative.");
        return false;
    }

    if (discount > subtotal) {
        showSaleToast("Discount cannot exceed subtotal.");
        saleDiscount.focus();
        return false;
    }

    return true;
}

/* ======================================
   SAVE SALE - POST API
====================================== */

async function saveSale(event) {

    event.preventDefault();

    if (!validateSaleForm()) return;

    const rows = saleItemsContainer.querySelectorAll(".sale-item-row");

    const items = [];

    rows.forEach(row => {

        const productId = Number(
            row.querySelector(".sale-product").value
        );

        const quantity = Number(
            row.querySelector(".sale-quantity").value
        );

        const product = productsData.find(
            item => item.id === productId
        );

        items.push({
            productId: productId,
            quantity: quantity,

            // Backend uses the database selling price.
            unitPrice: Number(product.sellingPrice || 0)
        });
    });

    const salePayload = {

        invoiceNumber: saleInvoiceNumber.value,

        customerId: Number(saleCustomer.value),

        saleDate: new Date(
            `${saleDate.value}T12:00:00`
        ).toISOString(),

        discount: Number(saleDiscount.value || 0),

        notes: saleNotes.value.trim() || null,

        items: items
    };

    try {

        saveSaleBtn.disabled = true;
        saveSaleBtn.textContent = "Saving...";

        const response = await fetch(SALES_API, {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify(salePayload)
        });

        const result = await response.json().catch(() => null);

        if (!response.ok) {

            const errorMessage =
                result?.message ||
                result?.title ||
                result?.detail ||
                "Failed to create sale.";

            throw new Error(errorMessage);
        }

        showSaleToast("Sale created successfully!");

        closeSaleModal();

        // Refresh Sales List and Product Stock
        await Promise.all([
            loadSales(),
            loadProducts()
        ]);

    } catch (error) {

        console.error("Create Sale Error:", error);

        showSaleToast(error.message || "Unable to create sale.");

    } finally {

        saveSaleBtn.disabled = false;
        saveSaleBtn.textContent = "Save Sale";
    }
}

/* ======================================
   SAVE SALE FORM SUBMISSION
====================================== */

saleForm?.addEventListener("submit", saveSale);
