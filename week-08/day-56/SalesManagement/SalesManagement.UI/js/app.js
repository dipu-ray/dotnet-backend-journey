const API_BASE_URL = "https://localhost:7212/api";

let editingProductId = null;
let editingCustomerId = null;

let productsData = [];
let customersData = [];


// ======================================
// LOAD DASHBOARD
// ======================================

async function loadDashboard() {

    try {
        const [productsResponse, customersResponse, salesResponse] =
            await Promise.all([
                fetch(`${API_BASE_URL}/Products`),
                fetch(`${API_BASE_URL}/Customers`),
                fetch(`${API_BASE_URL}/Sales`)
            ]);

        if (!productsResponse.ok ||
            !customersResponse.ok ||
            !salesResponse.ok) {
            throw new Error("Failed to load dashboard data.");
        }

        const products = await productsResponse.json();
        const customers = await customersResponse.json();
        const sales = await salesResponse.json();

        document.getElementById("totalProductsCount").textContent =
            products.length;

        document.getElementById("totalCustomersCount").textContent =
            customers.length;

        document.getElementById("totalSalesCount").textContent =
            sales.length;

    } catch (error) {
        console.error("Dashboard Error:", error);
    }
}


// ======================================
// LOAD PRODUCTS
// ======================================

async function loadProducts() {

    const tableBody = document.getElementById("productsTableBody");

    try {
        const response = await fetch(`${API_BASE_URL}/Products`);

        if (!response.ok) {
            throw new Error("Failed to load products");
        }

        const products = await response.json();
        productsData = products;

        tableBody.innerHTML = "";

        if (products.length === 0) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="7" class="text-center text-muted">
                        No products found.
                    </td>
                </tr>
            `;
            return;
        }

        products.forEach(product => {
            tableBody.innerHTML += `
                <tr>
                    <td>${product.id}</td>
                    <td>${product.name}</td>
                    <td>${product.productCode}</td>
                    <td>${product.purchasePrice}</td>
                    <td>${product.sellingPrice}</td>
                    <td>${product.stockQuantity}</td>
                    <td>
                        <button class="btn btn-sm btn-warning"
                            onclick="editProduct(${product.id})">
                            Edit
                        </button>

                        <button class="btn btn-sm btn-danger"
                            onclick="deleteProduct(${product.id})">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });

    } catch (error) {
        console.error("Product API Error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="7" class="text-center text-danger">
                    Failed to load products.
                </td>
            </tr>
        `;
    }
}


// ======================================
// LOAD CUSTOMERS
// ======================================

async function loadCustomers() {

    const tableBody = document.getElementById("customersTableBody");

    try {
        const response = await fetch(`${API_BASE_URL}/Customers`);

        if (!response.ok) {
            throw new Error("Failed to load customers");
        }

        const customers = await response.json();
        customersData = customers;

        const customerSelect = document.getElementById("saleCustomerId");

        customerSelect.innerHTML = '<option value="">Select Customer</option>';

        customers.forEach(customer => {
            customerSelect.innerHTML += `
                <option value="${customer.id}">
                    ${customer.name} (${customer.phone})
                </option>
            `;
        });

        tableBody.innerHTML = "";

        if (customers.length === 0) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="7" class="text-center text-muted">
                        No customers found.
                    </td>
                </tr>
            `;
            return;
        }

        customers.forEach(customer => {
            tableBody.innerHTML += `
                <tr>
                    <td>${customer.id}</td>
                    <td>${customer.name}</td>
                    <td>${customer.phone}</td>
                    <td>${customer.email || ""}</td>
                    <td>${customer.address || ""}</td>
                    <td>${customer.openingBalance}</td>
                    <td>
                        <button class="btn btn-sm btn-warning"
                            onclick="editCustomer(${customer.id})">
                            Edit
                        </button>

                        <button class="btn btn-sm btn-danger"
                            onclick="deleteCustomer(${customer.id})">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });

    } catch (error) {
        console.error("Customer API Error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="7" class="text-center text-danger">
                    Failed to load customers.
                </td>
            </tr>
        `;
    }
}


// ======================================
// LOAD SALES
// ======================================

async function loadSales() {

    const tableBody = document.getElementById("salesTableBody");

    try {

        if (customersData.length === 0) {
            await loadCustomers();
        }

        const response = await fetch(`${API_BASE_URL}/Sales`);

        if (!response.ok) {
            throw new Error("Failed to load sales");
        }

        const sales = await response.json();

        tableBody.innerHTML = "";

        if (sales.length === 0) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="8" class="text-center text-muted">
                        No sales found.
                    </td>
                </tr>
            `;
            return;
        }

        sales.forEach(sale => {

            const customer = customersData.find(
                c => c.id === sale.customerId
            );

            const customerName = customer
                ? customer.name
                : "Unknown Customer";

            tableBody.innerHTML += `
                <tr>
                    <td>${sale.id}</td>
                    <td>${sale.invoiceNumber}</td>
                    <td>${customerName}</td>
                    <td>${new Date(sale.saleDate).toLocaleDateString()}</td>
                    <td>${sale.totalAmount}</td>
                    <td>${sale.discount}</td>
                    <td>${sale.netAmount}</td>
                    <td>
                        <button class="btn btn-sm btn-info text-white"
                            onclick="viewSaleDetails(${sale.id})">
                            View Details
                        </button>
                    </td>
                </tr>
            `;
        });

    } catch (error) {
        console.error("Sales API Error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center text-danger">
                    Failed to load sales.
                </td>
            </tr>
        `;
    }
}


// ======================================
// VIEW SALE DETAILS
// ======================================

async function viewSaleDetails(saleId) {

    const tableBody = document.getElementById("saleDetailsTableBody");

    tableBody.innerHTML = `
        <tr>
            <td colspan="4" class="text-center">
                Loading...
            </td>
        </tr>
    `;

    try {

        // Ensure products and customers are loaded
        if (productsData.length === 0) {
            await loadProducts();
        }

        if (customersData.length === 0) {
            await loadCustomers();
        }

        // Get Sale Information
        const saleResponse = await fetch(
            `${API_BASE_URL}/Sales/${saleId}`
        );

        if (!saleResponse.ok) {
            throw new Error("Failed to load invoice information.");
        }

        const sale = await saleResponse.json();

        // Get Sale Details
        const detailsResponse = await fetch(
            `${API_BASE_URL}/SaleDetails/sale/${saleId}`
        );

        if (!detailsResponse.ok) {
            throw new Error("Failed to load product details.");
        }

        const details = await detailsResponse.json();

        // Find Customer
        const customer = customersData.find(
            c => c.id === sale.customerId
        );

        // Invoice Information
        document.getElementById("detailsInvoiceNumber").textContent =
            sale.invoiceNumber;

        document.getElementById("detailsCustomerName").textContent =
            customer ? customer.name : "Unknown Customer";

        document.getElementById("detailsSaleDate").textContent =
            new Date(sale.saleDate).toLocaleDateString();

        // Product Details Table
        tableBody.innerHTML = "";

        if (details.length === 0) {

            tableBody.innerHTML = `
                <tr>
                    <td colspan="4" class="text-center text-muted">
                        No product details found.
                    </td>
                </tr>
            `;

        } else {

            details.forEach(detail => {

                const product = productsData.find(
                    p => p.id === detail.productId
                );

                const productName = product
                    ? product.name
                    : `Product #${detail.productId}`;

                const row = document.createElement("tr");

                const nameCell = document.createElement("td");
                nameCell.textContent = productName;

                const quantityCell = document.createElement("td");
                quantityCell.textContent = detail.quantity;

                const priceCell = document.createElement("td");
                priceCell.textContent =
                    Number(detail.unitPrice).toFixed(2);

                const totalCell = document.createElement("td");
                totalCell.textContent =
                    Number(detail.totalPrice).toFixed(2);

                row.appendChild(nameCell);
                row.appendChild(quantityCell);
                row.appendChild(priceCell);
                row.appendChild(totalCell);

                tableBody.appendChild(row);
            });
        }

        // Amount Summary
        document.getElementById("detailsTotalAmount").textContent =
            Number(sale.totalAmount).toFixed(2);

        document.getElementById("detailsDiscount").textContent =
            Number(sale.discount).toFixed(2);

        document.getElementById("detailsNetAmount").textContent =
            Number(sale.netAmount).toFixed(2);

        // Show Modal
        const modalElement = document.getElementById("saleDetailsModal");

        const modal = new bootstrap.Modal(modalElement);

        modal.show();

    } catch (error) {

        console.error("Sale Details Error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="4" class="text-center text-danger">
                    Failed to load sale details.
                </td>
            </tr>
        `;

        alert("Error loading invoice details: " + error.message);
    }
}


// ======================================
// PAGE LOAD
// ======================================

document.addEventListener("DOMContentLoaded", async function () {

    await loadProducts();

    await loadCustomers();

    await loadSales();

    await loadDashboard();

});


// ======================================
// ADD / UPDATE PRODUCT
// ======================================

document.getElementById("productForm").addEventListener("submit", async function (event) {

    event.preventDefault();

    const product = {
        id: editingProductId || 0,
        name: document.getElementById("productName").value,
        productCode: document.getElementById("productCode").value,
        categoryId: 1,
        purchasePrice: parseFloat(document.getElementById("purchasePrice").value),
        sellingPrice: parseFloat(document.getElementById("sellingPrice").value),
        stockQuantity: parseFloat(document.getElementById("stockQuantity").value),
        description: document.getElementById("productDescription").value,
        isActive: true
    };

    try {
        let response;

        if (editingProductId !== null) {

            response = await fetch(`${API_BASE_URL}/Products/${editingProductId}`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(product)
            });

        } else {

            response = await fetch(`${API_BASE_URL}/Products`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(product)
            });
        }

        if (!response.ok) {
            throw new Error("Failed to save product");
        }

        alert(editingProductId !== null
            ? "Product updated successfully!"
            : "Product saved successfully!");

        document.getElementById("productForm").reset();

        editingProductId = null;

        document.getElementById("productModalTitle").textContent = "Add New Product";
        document.getElementById("productSubmitButton").textContent = "Save Product";

        const modalElement = document.getElementById("productModal");
        bootstrap.Modal.getInstance(modalElement).hide();

        await loadProducts();

    } catch (error) {
        console.error("Product Save Error:", error);
        alert("Failed to save product!");
    }
});


// ======================================
// EDIT PRODUCT
// ======================================

async function editProduct(id) {

    try {
        const response = await fetch(`${API_BASE_URL}/Products/${id}`);

        if (!response.ok) {
            throw new Error("Failed to get product");
        }

        const product = await response.json();

        editingProductId = id;

        document.getElementById("productName").value = product.name;
        document.getElementById("productCode").value = product.productCode;
        document.getElementById("purchasePrice").value = product.purchasePrice;
        document.getElementById("sellingPrice").value = product.sellingPrice;
        document.getElementById("stockQuantity").value = product.stockQuantity;
        document.getElementById("productDescription").value = product.description || "";

        document.getElementById("productModalTitle").textContent = "Edit Product";
        document.getElementById("productSubmitButton").textContent = "Update Product";

        const modalElement = document.getElementById("productModal");
        new bootstrap.Modal(modalElement).show();

    } catch (error) {
        console.error("Product Edit Error:", error);
        alert("Failed to load product details!");
    }
}


// ======================================
// DELETE PRODUCT
// ======================================

async function deleteProduct(id) {

    const confirmDelete = confirm("Are you sure you want to delete this product?");

    if (!confirmDelete) {
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/Products/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Failed to delete product");
        }

        alert("Product deleted successfully!");

        await loadProducts();

    } catch (error) {
        console.error("Product Delete Error:", error);
        alert("Failed to delete product!");
    }
}


// ======================================
// ADD / UPDATE CUSTOMER
// ======================================

document.getElementById("customerForm").addEventListener("submit", async function (event) {

    event.preventDefault();

    const customer = {
        id: editingCustomerId || 0,
        name: document.getElementById("customerName").value,
        phone: document.getElementById("customerPhone").value,
        email: document.getElementById("customerEmail").value,
        address: document.getElementById("customerAddress").value,
        openingBalance: parseFloat(document.getElementById("openingBalance").value) || 0
    };

    try {
        let response;

        if (editingCustomerId !== null) {

            response = await fetch(`${API_BASE_URL}/Customers/${editingCustomerId}`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(customer)
            });

        } else {

            response = await fetch(`${API_BASE_URL}/Customers`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(customer)
            });
        }

        if (!response.ok) {
            throw new Error("Failed to save customer");
        }

        alert(editingCustomerId !== null
            ? "Customer updated successfully!"
            : "Customer saved successfully!");

        document.getElementById("customerForm").reset();

        editingCustomerId = null;

        document.getElementById("customerModalTitle").textContent = "Add New Customer";
        document.getElementById("customerSubmitButton").textContent = "Save Customer";

        const modalElement = document.getElementById("customerModal");
        bootstrap.Modal.getInstance(modalElement).hide();

        await loadCustomers();
        await loadSales();

    } catch (error) {
        console.error("Customer Save Error:", error);
        alert("Failed to save customer!");
    }
});


// ======================================
// EDIT CUSTOMER
// ======================================

async function editCustomer(id) {

    try {
        const response = await fetch(`${API_BASE_URL}/Customers/${id}`);

        if (!response.ok) {
            throw new Error("Failed to get customer");
        }

        const customer = await response.json();

        editingCustomerId = id;

        document.getElementById("customerName").value = customer.name;
        document.getElementById("customerPhone").value = customer.phone;
        document.getElementById("customerEmail").value = customer.email || "";
        document.getElementById("customerAddress").value = customer.address || "";
        document.getElementById("openingBalance").value = customer.openingBalance;

        document.getElementById("customerModalTitle").textContent = "Edit Customer";
        document.getElementById("customerSubmitButton").textContent = "Update Customer";

        const modalElement = document.getElementById("customerModal");
        new bootstrap.Modal(modalElement).show();

    } catch (error) {
        console.error("Customer Edit Error:", error);
        alert("Failed to load customer details!");
    }
}


// ======================================
// DELETE CUSTOMER
// ======================================

async function deleteCustomer(id) {

    const confirmDelete = confirm("Are you sure you want to delete this customer?");

    if (!confirmDelete) {
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/Customers/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Failed to delete customer");
        }

        alert("Customer deleted successfully!");

        await loadCustomers();
        await loadSales();

    } catch (error) {
        console.error("Customer Delete Error:", error);
        alert("Failed to delete customer!");
    }
}


// ======================================
// SALE PRODUCT ROWS
// ======================================

function addSaleProductRow() {

    const tableBody = document.getElementById("saleProductsTableBody");

    if (productsData.length === 0) {
        alert("No products available. Please add a product first.");
        return;
    }

    const row = document.createElement("tr");

    let productOptions = `
        <option value="">Select Product</option>
    `;

    productsData.forEach(product => {
        productOptions += `
            <option value="${product.id}">
                ${product.name} (${product.productCode})
            </option>
        `;
    });

    row.innerHTML = `
        <td>
            <select class="form-select sale-product" required>
                ${productOptions}
            </select>
        </td>

        <td>
            <input type="number"
                   class="form-control sale-quantity"
                   value="1"
                   min="0.01"
                   step="0.01"
                   required>
        </td>

        <td>
            <input type="number"
                   class="form-control sale-unit-price"
                   value="0"
                   min="0"
                   step="0.01"
                   required>
        </td>

        <td>
            <input type="number"
                   class="form-control sale-total"
                   value="0"
                   readonly>
        </td>

        <td>
            <button type="button"
                    class="btn btn-sm btn-danger remove-sale-product">
                Remove
            </button>
        </td>
    `;

    tableBody.appendChild(row);
}


// ======================================
// CALCULATE SALE TOTAL
// ======================================

function calculateSaleTotals() {

    const rows = document.querySelectorAll("#saleProductsTableBody tr");

    let totalAmount = 0;

    rows.forEach(row => {

        const quantity = parseFloat(
            row.querySelector(".sale-quantity").value
        ) || 0;

        const unitPrice = parseFloat(
            row.querySelector(".sale-unit-price").value
        ) || 0;

        const rowTotal = quantity * unitPrice;

        row.querySelector(".sale-total").value = rowTotal.toFixed(2);

        totalAmount += rowTotal;
    });

    const discount = parseFloat(
        document.getElementById("discount").value
    ) || 0;

    document.getElementById("totalAmount").value =
        totalAmount.toFixed(2);

    document.getElementById("netAmount").value =
        Math.max(0, totalAmount - discount).toFixed(2);
}


// ======================================
// SALE PRODUCT EVENTS
// ======================================

document.getElementById("addSaleProductButton")
    .addEventListener("click", function () {

        addSaleProductRow();
        calculateSaleTotals();
    });


document.getElementById("saleProductsTableBody")
    .addEventListener("change", function (event) {

        if (event.target.classList.contains("sale-product")) {

            const selectedId = parseInt(event.target.value);

            const product = productsData.find(
                p => p.id === selectedId
            );

            const row = event.target.closest("tr");

            if (product) {
                row.querySelector(".sale-unit-price").value =
                    product.sellingPrice;
            } else {
                row.querySelector(".sale-unit-price").value = 0;
            }

            calculateSaleTotals();
        }
    });


document.getElementById("saleProductsTableBody")
    .addEventListener("input", function (event) {

        if (
            event.target.classList.contains("sale-quantity") ||
            event.target.classList.contains("sale-unit-price")
        ) {
            calculateSaleTotals();
        }
    });


document.getElementById("saleProductsTableBody")
    .addEventListener("click", function (event) {

        if (event.target.classList.contains("remove-sale-product")) {

            event.target.closest("tr").remove();

            calculateSaleTotals();
        }
    });


// ======================================
// DISCOUNT CALCULATION
// ======================================

document.getElementById("discount")
    .addEventListener("input", calculateSaleTotals);


// ======================================
// INITIALIZE SALE MODAL
// ======================================

document.getElementById("saleModal")
    .addEventListener("show.bs.modal", function () {

        const tableBody = document.getElementById("saleProductsTableBody");

        if (tableBody.children.length === 0) {
            addSaleProductRow();
        }

        calculateSaleTotals();
    });


// ======================================
// SAVE SALE
// ======================================

document.getElementById("saleForm")
    .addEventListener("submit", async function (event) {

        event.preventDefault();

        const invoiceNumber =
            document.getElementById("invoiceNumber").value.trim();

        const customerId =
            parseInt(document.getElementById("saleCustomerId").value);

        const saleDate =
            document.getElementById("saleDate").value;

        const discount =
            parseFloat(document.getElementById("discount").value) || 0;

        const notes =
            document.getElementById("saleNotes").value.trim();

        const rows = document.querySelectorAll(
            "#saleProductsTableBody tr"
        );

        const items = [];

        rows.forEach(row => {

            const productId = parseInt(
                row.querySelector(".sale-product").value
            );

            const quantity = parseFloat(
                row.querySelector(".sale-quantity").value
            );

            const unitPrice = parseFloat(
                row.querySelector(".sale-unit-price").value
            );

            if (productId && quantity > 0 && unitPrice >= 0) {
                items.push({
                    productId: productId,
                    quantity: quantity,
                    unitPrice: unitPrice
                });
            }
        });

        if (items.length === 0) {
            alert("Please add at least one valid product.");
            return;
        }

        if (!customerId || !saleDate || !invoiceNumber) {
            alert("Please fill in all required fields.");
            return;
        }

        const saleData = {
            invoiceNumber: invoiceNumber,
            customerId: customerId,
            saleDate: saleDate,
            discount: discount,
            notes: notes,
            items: items
        };

        try {

            const response = await fetch(`${API_BASE_URL}/Sales`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(saleData)
            });

            const responseText = await response.text();

            let result;

            try {
                result = JSON.parse(responseText);
            } catch {
                result = { message: responseText };
            }

            if (!response.ok) {
                throw new Error(
                    result.message || "Failed to create sale."
                );
            }

            alert(
                `Sale created successfully!\n\n` +
                `Invoice: ${result.invoiceNumber}\n` +
                `Total: ${result.totalAmount}\n` +
                `Discount: ${result.discount}\n` +
                `Net Amount: ${result.netAmount}`
            );

            const saleModalElement =
                document.getElementById("saleModal");

            const modal =
                bootstrap.Modal.getInstance(saleModalElement);

            if (modal) {
                modal.hide();
            }

            document.getElementById("saleForm").reset();

            document.getElementById(
                "saleProductsTableBody"
            ).innerHTML = "";

            // Refresh tables
            await loadSales();
            await loadProducts();

        } catch (error) {

            console.error("Sale Error:", error);

            alert("Error creating sale: " + error.message);
        }
    });