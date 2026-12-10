
/* ======================================
   DASHBOARD FUNCTIONALITY - API INTEGRATION
====================================== */

// API URLs
const DASHBOARD_SALES_API = "https://localhost:7212/api/Sales";
const DASHBOARD_CUSTOMERS_API = "https://localhost:7212/api/Customers";
const DASHBOARD_PRODUCTS_API = "https://localhost:7212/api/Products";

// DOM Elements
const dashboardSection = document.getElementById("view-dashboard");
const chartCanvas = document.getElementById("salesChart");

// Currency Formatter
function formatCurrency(amount) {
    return "৳" + Number(amount || 0).toLocaleString("en-BD", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

// Fetch API Data
async function fetchDashboardData(url) {
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`API Error: ${response.status} - ${url}`);
    }

    return await response.json();
}

// Get Local Date Key
function getDateKey(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
}

// Update Dashboard Summary Cards
function updateDashboardCards(sales, customers, products) {

    const summaryCards = document.querySelectorAll(
        "#view-dashboard .grid > .liquid-glass"
    );

    if (summaryCards.length < 5) return;

    const now = new Date();

    // Monthly Revenue
    const monthlyRevenue = sales
        .filter(sale => {
            const saleDate = new Date(sale.saleDate);

            return (
                !isNaN(saleDate.getTime()) &&
                saleDate.getMonth() === now.getMonth() &&
                saleDate.getFullYear() === now.getFullYear()
            );
        })
        .reduce((total, sale) => {
            return total + Number(sale.netAmount || 0);
        }, 0);

    // Total Orders
    const totalOrders = sales.length;

    // Total Customers
    const totalCustomers = customers.length;

    // Total Products
    const totalProducts = products.length;

    // Total Stock Units
    const totalStockUnits = products.reduce((total, product) => {
        return total + Number(product.stockQuantity || 0);
    }, 0);

    // Card 1 - Monthly Revenue
    const revenueCard = summaryCards[0];

    revenueCard.querySelectorAll("p")[1].textContent =
        formatCurrency(monthlyRevenue);

    // Card 2 - Orders Completed
    const ordersCard = summaryCards[1];

    ordersCard.querySelectorAll("p")[1].textContent =
        totalOrders.toLocaleString("en-BD");

    // Card 3 - Registered Customers
    const customersCard = summaryCards[2];

    customersCard.querySelectorAll("p")[1].textContent =
        totalCustomers.toLocaleString("en-BD");

    // Card 4 - Total Products
    const productsCard = summaryCards[3];

    productsCard.querySelectorAll("p")[1].textContent =
        totalProducts.toLocaleString("en-BD");

    // Card 5 - Total Stock Units
    const stockCard = summaryCards[4];

    stockCard.querySelectorAll("p")[1].textContent =
        totalStockUnits.toLocaleString("en-BD");

}

// Generate Weekly Sales Data
function generateWeeklySalesData(sales) {

    const today = new Date();
    const labels = [];
    const dailySales = [];

    for (let i = 6; i >= 0; i--) {

        const currentDate = new Date(today);
        currentDate.setDate(today.getDate() - i);

        const dateKey = getDateKey(currentDate);

        labels.push(
            currentDate.toLocaleDateString("en-US", {
                weekday: "short"
            })
        );

        const dailyTotal = sales
            .filter(sale => {
                const saleDate = new Date(sale.saleDate);

                return (
                    !isNaN(saleDate.getTime()) &&
                    getDateKey(saleDate) === dateKey
                );
            })
            .reduce((total, sale) => {
                return total + Number(sale.netAmount || 0);
            }, 0);

        dailySales.push(dailyTotal);
    }

    return {
        labels,
        data: dailySales
    };
}

// Initialize Weekly Sales Chart
function initializeSalesChart(sales) {

    if (!chartCanvas || typeof Chart === "undefined") {
        return;
    }

    if (window.salesChartInstance) {
        window.salesChartInstance.destroy();
    }

    const ctx = chartCanvas.getContext("2d");

    // Chart Gradient
    const gradient = ctx.createLinearGradient(0, 0, 0, 300);

    gradient.addColorStop(0, "rgba(56, 189, 248, 0.35)");
    gradient.addColorStop(1, "rgba(56, 189, 248, 0)");

    const weeklyData = generateWeeklySalesData(sales);

    window.salesChartInstance = new Chart(ctx, {

        type: "line",

        data: {
            labels: weeklyData.labels,

            datasets: [{
                label: "Sales",
                data: weeklyData.data,

                borderColor: "#38bdf8",
                backgroundColor: gradient,

                borderWidth: 2.5,
                fill: true,
                tension: 0.4,

                pointRadius: 4,
                pointHoverRadius: 6,
                pointBackgroundColor: "#38bdf8",
                pointBorderColor: "#ffffff",
                pointBorderWidth: 2
            }]
        },

        options: {
            responsive: true,
            maintainAspectRatio: false,

            plugins: {
                legend: {
                    display: false
                },

                tooltip: {
                    backgroundColor: "rgba(15, 23, 42, 0.95)",
                    titleColor: "#ffffff",
                    bodyColor: "#cbd5e1",
                    padding: 12,
                    displayColors: false,

                    callbacks: {
                        label: function (context) {
                            return "Sales: " + formatCurrency(context.parsed.y);
                        }
                    }
                }
            },

            scales: {
                x: {
                    grid: {
                        display: false
                    },
                    ticks: {
                        color: "#94a3b8"
                    },
                    border: {
                        display: false
                    }
                },

                y: {
                    beginAtZero: true,

                    grid: {
                        color: "rgba(255,255,255,0.07)"
                    },

                    ticks: {
                        color: "#94a3b8",

                        callback: function (value) {
                            return "৳" + Number(value).toLocaleString("en-BD");
                        }
                    },

                    border: {
                        display: false
                    }
                }
            }
        }
    });
}

// Load Dashboard
async function loadDashboard() {

    try {

        const [sales, customers, products] = await Promise.all([
            fetchDashboardData(DASHBOARD_SALES_API),
            fetchDashboardData(DASHBOARD_CUSTOMERS_API),
            fetchDashboardData(DASHBOARD_PRODUCTS_API)
        ]);

        if (
            !Array.isArray(sales) ||
            !Array.isArray(customers) ||
            !Array.isArray(products)
        ) {
            throw new Error("Invalid API response format.");
        }

        // Update All Dashboard Cards
        updateDashboardCards(sales, customers, products);

        // Update Weekly Sales Chart
        initializeSalesChart(sales);

        console.log("Dashboard data loaded successfully.");

    } catch (error) {

        console.error("Dashboard loading failed:", error);

        if (typeof showToast === "function") {
            showToast("Failed to load dashboard data. Check API connection.");
        }
    }
}

// DOM Ready
document.addEventListener("DOMContentLoaded", () => {

    if (!dashboardSection) return;

    loadDashboard();

});
