# Sales Management System: Development Progress Report

**Date:** 10 December 2026
**Project:** Sales Management System
**Frontend:** HTML, CSS, JavaScript, Tailwind CSS (**Liquid Glass** design)
**Backend:** ASP.NET Core Web API (.NET 10)
**Database:** SQL Server
**Chart library:** Chart.js
**Status:** Core frontend API integration completed. Dashboard verification and extra inventory features are pending.

> **About this document:** the work, the endpoints, the features, and the test results come from today's development notes. Sections marked **Illustrative** or **Proposed** add examples, code sketches, and suggestions to explain the logic. The real code and the real property names may differ, so confirm them against the source.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Architecture of the Integration](#2-architecture-of-the-integration)
- [3. Products Module](#3-products-module)
- [4. Customers Module](#4-customers-module)
- [5. Sales Module](#5-sales-module)
- [6. Invoice Details and Printing](#6-invoice-details-and-printing)
- [7. Dashboard](#7-dashboard)
- [8. UI and Design Preservation](#8-ui-and-design-preservation)
- [9. Project File Structure](#9-project-file-structure)
- [10. Browser Console Verification](#10-browser-console-verification)
- [11. Completed Work Summary](#11-completed-work-summary)
- [12. Next Development Tasks](#12-next-development-tasks)
- [13. Development Notes](#13-development-notes)

---

## 1. Overview

Today, the **frontend API integration** and the **dashboard development** were continued.

**Main objective:** connect the **existing Liquid Glass frontend design** with the **ASP.NET Core Web API**, while **preserving the existing UI design and business functionality**.

**Modules integrated today**

| # | Module |
|---|--------|
| 1 | **Products** |
| 2 | **Customers** |
| 3 | **Sales** |
| 4 | **Invoice Details** |
| 5 | **Dashboard** |

**Backend API base URL**
```text
https://localhost:7212/api
```

> The earlier version of the project used Bootstrap for the interface. The current **Liquid Glass** frontend uses **Tailwind CSS**.

---

## 2. Architecture of the Integration

```
Browser (HTML pages + JavaScript files)
   │  fetch() requests (JSON)
   ▼
ASP.NET Core Web API  (https://localhost:7212/api)
   │  business rules (prices, stock, totals)
   ▼
SQL Server database
```

| Responsibility | Where it lives |
|----------------|----------------|
| **Display**, forms, search, filters, charts | **Frontend** (HTML, CSS, JavaScript) |
| **Business rules**: prices, stock checks, stock deduction and restoration, totals | **Backend** (API) |
| **Data storage** | **Database** |

**No backend business logic was moved into the frontend.**

### How the frontend files work (pattern)

Each page has its **own JavaScript file**, which:
1. **Loads** the data from the API when the page opens.
2. **Renders** the data in the page (tables, cards, charts).
3. Sends **create, update, and delete** requests when the user acts.
4. **Reloads** the data and shows a **toast notification** (success or error).

---

## 3. Products Module

| Item | Details |
|------|---------|
| **Page** | `products.html` |
| **JavaScript file** | `js/products.js` |

### API endpoints

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Products` | Get all products |
| GET | `/api/Products/{id}` | Get a product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |

### Implemented features

| Feature | Details |
|---------|---------|
| Load | **Load products** from the database |
| Add | **Add new products** |
| Edit | **Edit existing products** |
| Delete | **Delete products** |
| Search | **Search** by **product name** and **product code** |
| Filter | **Filter** by **stock status** |
| Statistics | **Display product statistics** |
| Persistence | Changes are **saved in the database** |

### Testing status

| Test | Result |
|------|--------|
| GET | Successful |
| POST | Successful |
| PUT | Successful |
| DELETE | Successful |
| Search | Successful |
| Data persistence | **Verified** |

---

## 4. Customers Module

| Item | Details |
|------|---------|
| **Page** | `customers.html` |
| **JavaScript file** | `js/customers.js` |

### API endpoints

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Customers` | Get all customers |
| GET | `/api/Customers/{id}` | Get a customer by ID |
| POST | `/api/Customers` | Create a customer |
| PUT | `/api/Customers/{id}` | Update a customer |
| DELETE | `/api/Customers/{id}` | Delete a customer |

### Implemented features

| Feature | Details |
|---------|---------|
| Load | **Load customers** from the database |
| Add | **Add new customers** |
| Edit | **Edit customer information** |
| Delete | **Delete customers**, with a **delete confirmation modal** |
| Search | **Search customers** |
| Validation | **Customer form validation** |
| Feedback | **Toast notifications** |

### Testing status

| Test | Result |
|------|--------|
| GET | Successful |
| POST | Successful |
| PUT | Successful |
| DELETE | Successful |
| Search | Successful |
| Modal functionality | **Verified** |

---

## 5. Sales Module

| Item | Details |
|------|---------|
| **Page** | `sales.html` |
| **JavaScript file** | `js/sales.js` |

### API endpoints

| Method | Endpoint | Function |
|--------|----------|----------|
| GET | `/api/Sales` | Get all sales |
| GET | `/api/Sales/{id}` | Get the sale details |
| POST | `/api/Sales` | Create a new sale |
| DELETE | `/api/Sales/{id}` | Delete a sale |

### Implemented features

| Feature | Details |
|---------|---------|
| Load | **Load sales records** from the database |
| Create | **Create new sales** |
| Selection | **Select customers and products** |
| Items | **Add multiple products** to a sale |
| Totals | **Calculate the sale totals** |
| Discount | **Apply discounts** |
| Save | **Save sales** to the database |
| Invoice | **View the invoice details** |
| Delete | **Delete sales records** |

### Important business logic

**The backend calculates the product prices with the actual selling prices stored in the database.**
The frontend **cannot override** the authoritative product selling price by sending a different price.

**Why this matters:** any value sent by the browser can be changed by a user (for example in the browser's developer tools or with an API tool). If the server **trusted the price** from the request, a user could **sell a product at any price**. The server therefore reads the price from the database and **ignores any price sent by the client**.

| | Trusting the client | What the system does |
|---|---------------------|----------------------|
| Price | Used as sent | **Read from the database** |
| Risk | Wrong or manipulated totals | **Totals always correct** |

#### When a sale is created

```
1. Validate that the products exist and are available
        ↓
2. Validate the requested quantities
        ↓
3. Retrieve the selling prices from the database
        ↓
4. Calculate the sale total and the net amount
        ↓
5. Save the sale and the sale details
        ↓
6. Deduct the sold quantities from the product stock
```

#### When a sale is deleted

```
1. Retrieve the related sale details
        ↓
2. Restore the previously deducted product stock
        ↓
3. Delete the sale details
        ↓
4. Delete the sale record
```

**Example (Illustrative)**

| Event | Product stock |
|-------|--------------:|
| Before the sale | 10 |
| After a sale of 2 units | **8** (deducted) |
| After that sale is **deleted** | **10** (restored) |

Stock changes and record changes should happen **together**, ideally inside **one database transaction**, so that a failure cannot leave the stock and the sales out of step.

### Testing status

| Test | Result |
|------|--------|
| GET all sales | Successful |
| GET sale by ID | Successful |
| POST sale | Successful |
| Database product price validation | **Verified** |
| Stock deduction | **Verified** |
| DELETE sale | Successful |
| Stock restoration | **Verified** |

---

## 6. Invoice Details and Printing

| Item | Details |
|------|---------|
| **Files** | `sales.html` and `js/sales.js` |
| **What was added** | An **Invoice Details modal** on the Sales page |

### Implemented features

| Feature | Details |
|---------|---------|
| Open | A **View** button for each sales record |
| Load | Load the invoice details **using the sale ID** |
| Header | **Invoice number**, **customer name**, **sale date**, and **sale notes** |
| Items | **Product names and codes**, **quantities**, **unit prices**, and **item totals** |
| Summary | **Subtotal**, **discount**, and **net amount** |
| Print | **Print invoice** functionality |

### Layout of the invoice (Illustrative)

```
┌──────────────────────────────────────────────┐
│ Invoice No: ____        Date: ____           │
│ Customer:   ____        Notes: ____          │
├──────────────────────────────────────────────┤
│ Product (code)   Qty   Unit price   Total    │
│ ...              ...   ...          ...      │
├──────────────────────────────────────────────┤
│                      Subtotal:      ____     │
│                      Discount:      ____     │
│                      Net amount:    ____     │
└──────────────────────────────────────────────┘
```

### Testing status

| Test | Result |
|------|--------|
| View Invoice | Successful |
| Invoice Details | Successful |
| Product Details | Successful |
| Invoice Summary | Successful |
| Print Invoice | Successful |

---

## 7. Dashboard

| Item | Details |
|------|---------|
| **Files** | `index.html` and `js/dashboard.js` |
| **What was done** | The Dashboard was connected to the backend APIs |

### API endpoints used

| Endpoint | Purpose |
|----------|---------|
| `/api/Sales` | Sales and revenue information |
| `/api/Customers` | Customer information |
| `/api/Products` | Product and stock information |

### Dashboard KPI cards

The Dashboard has **five dynamic KPI cards**.

| KPI | Data source | Calculation |
|-----|-------------|-------------|
| **Monthly Revenue** | Sales API | The **current month's net amount** |
| **Orders Completed** | Sales API | The **total number of sales records** |
| **Registered Customers** | Customers API | The **total number of customer records** |
| **Total Products** | Products API | The **total number of product records** |
| **Total Stock Units** | Products API | The **sum of the stock quantities** |

#### KPI logic (Illustrative)

```javascript
const API_BASE_URL = "https://localhost:7212/api";

async function loadDashboard() {
    // load the three data sets at the same time
    const [sales, customers, products] = await Promise.all([
        fetch(`${API_BASE_URL}/Sales`).then(r => r.json()),
        fetch(`${API_BASE_URL}/Customers`).then(r => r.json()),
        fetch(`${API_BASE_URL}/Products`).then(r => r.json())
    ]);

    const now = new Date();

    const monthlyRevenue = sales
        .filter(s => {
            const d = new Date(s.saleDate);
            return d.getFullYear() === now.getFullYear() && d.getMonth() === now.getMonth();
        })
        .reduce((sum, s) => sum + s.netAmount, 0);          // current month's net amount

    const ordersCompleted     = sales.length;               // total sales records
    const registeredCustomers = customers.length;           // total customer records
    const totalProducts       = products.length;            // total product records
    const totalStockUnits     = products.reduce((sum, p) => sum + p.stock, 0);   // sum of stock
}
```

### Weekly Sales chart

A **dynamic Weekly Sales Trend** chart was implemented with **Chart.js**.

| Feature | Details |
|---------|---------|
| Data | Uses **real sales data** from the backend |
| Period | Displays the **last seven days** |
| Calculation | Calculates the **daily sales using `netAmount`** |
| Currency | Displays the sales amounts in **Bangladeshi Taka** |
| Styling | Keeps the **existing gradient and chart styling** |
| Layout | Supports a **responsive layout** |

#### How the daily totals are built (Illustrative)

```javascript
function getLast7DaysSales(sales) {
    const days = [];
    for (let i = 6; i >= 0; i--) {
        const d = new Date();
        d.setHours(0, 0, 0, 0);
        d.setDate(d.getDate() - i);
        days.push(d);                                        // the last 7 days, oldest first
    }

    return days.map(day => {
        const nextDay = new Date(day);
        nextDay.setDate(day.getDate() + 1);

        const total = sales
            .filter(s => {
                const t = new Date(s.saleDate);
                return t >= day && t < nextDay;              // sales of that day
            })
            .reduce((sum, s) => sum + s.netAmount, 0);       // sum of netAmount

        return { label: day.toLocaleDateString("en-US", { weekday: "short" }), total };
    });
}
```

| Point | Why it matters |
|-------|----------------|
| All **seven days** are always created, even a day with no sales | A day without sales shows **0**, and the chart has no gaps |
| The date range uses `>= day` and `< nextDay` | Includes the whole day, and avoids time-of-day mistakes |
| `netAmount` is used (not the total before discount) | The chart shows the **real revenue** |

### Dashboard testing

| Test | Result |
|------|--------|
| Sales API connection | Successful |
| Customers API connection | Successful |
| Products API connection | **Integrated** |
| Dashboard loading message | **Confirmed** in the browser console |

---

## 8. UI and Design Preservation

The existing **Liquid Glass design was preserved** during the API integration.

| Design element retained |
|-------------------------|
| Liquid Glass UI |
| Ambient background effects |
| Responsive navbar |
| Sidebar navigation |
| Mobile sidebar |
| Theme switcher |
| Existing color themes |
| Glass cards |
| Modal designs |
| Toast notifications |
| Chart styling |
| Responsive layouts |

**No backend business logic was moved into the frontend.**

---

## 9. Project File Structure

```text
SalesManagement.UI/
│
├── index.html
├── products.html
├── customers.html
├── sales.html
│
├── css/
│   └── style.css
│
└── js/
    ├── app.js
    ├── theme.js
    ├── dashboard.js
    ├── products.js
    ├── customers.js
    └── sales.js
```

| File | Purpose |
|------|---------|
| `index.html` | The **Dashboard** page |
| `products.html` | The **Products** page |
| `customers.html` | The **Customers** page |
| `sales.html` | The **Sales** page, with the **Invoice Details modal** |
| `css/style.css` | The custom styles (the Liquid Glass effects) |
| `js/app.js` | Shared frontend logic |
| `js/theme.js` | The **theme switcher** |
| `js/dashboard.js` | The **Dashboard** data, KPI cards, and chart |
| `js/products.js` | The **Products** API integration |
| `js/customers.js` | The **Customers** API integration |
| `js/sales.js` | The **Sales** and **Invoice** API integration |

---

## 10. Browser Console Verification

While testing the Dashboard, this message was seen:

```text
dashboard.js:301 Dashboard data loaded successfully.
```

This confirms that the dashboard's API calls **completed** and the data was loaded.

This Tailwind CSS warning was also seen:

```text
cdn.tailwindcss.com should not be used in production.
```

| Question | Answer |
|----------|--------|
| What is it? | A **production deployment warning** |
| Is it an API integration error? | **No.** The JavaScript and the API integration are not affected |
| What to do for production? | Build the CSS with the **Tailwind CLI** or **PostCSS**, instead of loading the **CDN script** |

**Production setup (outline, follow the official Tailwind guide for the version used)**
1. Install Tailwind CSS and its CLI with **npm**.
2. Create an input CSS file that imports Tailwind.
3. **Build** the CSS into a single static file (for example `css/tailwind.css`).
4. **Replace** the CDN `<script>` in the HTML pages with a link to the built CSS file.
5. Rebuild the CSS whenever the classes change.

---

## 11. Completed Work Summary

| Module / Feature | Status |
|------------------|--------|
| Products API Integration | **Completed** |
| Products CRUD Testing | **Completed** |
| Customers API Integration | **Completed** |
| Customers CRUD Testing | **Completed** |
| Sales API Integration | **Completed** |
| Sales Creation | **Completed** |
| Stock Deduction | **Completed** |
| Stock Restoration | **Completed** |
| Invoice Details | **Completed** |
| Print Invoice | **Completed** |
| Dashboard Sales API | **Integrated** |
| Dashboard Customers API | **Integrated** |
| Dashboard Products API | **Integrated** |
| Dynamic KPI Cards | **Implemented** |
| Weekly Sales Chart | **Implemented** |

---

## 12. Next Development Tasks

| # | Task | Details |
|---|------|---------|
| 1 | **Verify the five KPI values** | Compare each KPI with the **actual database records** |
| 2 | **Verify the Weekly Sales chart** | Compare it with the **actual sales records** |
| 3 | **Implement Low Stock Alert** | Warn about products with low stock |
| 4 | **Implement Inventory Health Summary** | Summarize the stock situation |
| 5 | **Review the complete application** | Look for **UI and API integration** issues |
| 6 | **Final end-to-end testing** | Test the full flow in the browser |
| 7 | **Prepare for production deployment** | Including the Tailwind production build |

### Task 1 and 2: Verification plan (Proposed)

Compare the dashboard with the database. The table and column names below are **examples**, so adjust them to the real names.

| KPI | Check in SQL | Dashboard value | Database value | Match? |
|-----|--------------|-----------------|----------------|--------|
| Monthly Revenue | See below | [ ] | [ ] | [ ] |
| Orders Completed | `SELECT COUNT(*) FROM Sales;` | [ ] | [ ] | [ ] |
| Registered Customers | `SELECT COUNT(*) FROM Customers;` | [ ] | [ ] | [ ] |
| Total Products | `SELECT COUNT(*) FROM Products;` | [ ] | [ ] | [ ] |
| Total Stock Units | `SELECT SUM(CurrentStock) FROM Products;` | [ ] | [ ] | [ ] |

```sql
-- Monthly Revenue: the current month's net amount
SELECT SUM(NetAmount) AS MonthlyRevenue
FROM Sales
WHERE SaleDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
  AND SaleDate <  DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

-- Weekly Sales: daily net amount for the last 7 days (days without sales are not returned)
SELECT CAST(SaleDate AS DATE) AS SaleDay, SUM(NetAmount) AS DailySales
FROM Sales
WHERE SaleDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
GROUP BY CAST(SaleDate AS DATE)
ORDER BY SaleDay;
```

**How to verify**
1. Note the dashboard values.
2. Run the SQL queries and compare.
3. Add a **new sale** and check that **Monthly Revenue, Orders Completed, Total Stock Units, and the chart** change correctly.
4. **Delete** that sale and check that the values go back (the **stock is restored**).
5. Test an **empty database** and a **sale on the first or last day of the month** (boundary cases).

### Task 3 and 4: Low Stock Alert and Inventory Health Summary (Proposed)

| Feature | Proposed definition |
|---------|---------------------|
| **Out of stock** | Stock is **0** |
| **Low stock** | Stock is above 0 and **at or below a threshold** (for example 10, ideally configurable) |
| **In stock** | Stock is **above the threshold** |
| **Low Stock Alert** | A **card or list** of the products that are **low** or **out of stock**, with their current stock |
| **Inventory Health Summary** | The **number of products in each group** (in stock, low, out of stock), and optionally the **total stock value** (stock × purchase price) |

Use the **same thresholds** as the **stock status filter** of the Products page, so that both pages **agree**.

```sql
-- Inventory health counts (Proposed, threshold = 10)
SELECT
    SUM(CASE WHEN CurrentStock = 0                  THEN 1 ELSE 0 END) AS OutOfStock,
    SUM(CASE WHEN CurrentStock BETWEEN 1 AND 10     THEN 1 ELSE 0 END) AS LowStock,
    SUM(CASE WHEN CurrentStock > 10                 THEN 1 ELSE 0 END) AS InStock
FROM Products;
```

---

## 13. Development Notes

- **Preserve** the current Liquid Glass frontend design.
- **Do not reuse** the old frontend design.
- Keep the **frontend and backend responsibilities separate**.
- **Maintain the existing API routes** unless changes are necessary.
- **Test every API operation** before considering a module complete.
- **Avoid unnecessary changes** to the existing HTML and CSS.
- Continue development **one file at a time**.

---

**Documentation updated:** 10 December 2026

**Project status:** Core frontend API integration is completed. **Dashboard verification** and **additional inventory features** (Low Stock Alert and Inventory Health Summary) are pending.