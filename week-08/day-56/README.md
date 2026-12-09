# Sales Management System: Final Project Documentation

**Date:** 9 December 2026
**Project:** Sales Management System (General Trading Business)
**Status:** **Completed**
**Stack:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server, HTML, CSS, Bootstrap, JavaScript

> **About this document:** the project facts (features, technology, structure, endpoints, testing, and status) come from the project README. Sections marked **Illustrative** show concepts with **example code or example data**. The real property names and code in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Project Overview](#1-project-overview)
- [2. Features at a Glance](#2-features-at-a-glance)
- [3. Technology Stack](#3-technology-stack)
- [4. Architecture](#4-architecture)
- [5. Design Patterns and Concepts](#5-design-patterns-and-concepts)
- [6. Database Entities](#6-database-entities)
- [7. Features in Detail](#7-features-in-detail)
- [8. The Sale Workflow](#8-the-sale-workflow)
- [9. API Reference](#9-api-reference)
- [10. Frontend and API Integration](#10-frontend-and-api-integration)
- [11. Final Testing](#11-final-testing)
- [12. How to Run the Project](#12-how-to-run-the-project)
- [13. Troubleshooting](#13-troubleshooting)
- [14. Project Completion Status](#14-project-completion-status)
- [15. Possible Future Improvements](#15-possible-future-improvements)
- [16. Conclusion](#16-conclusion)

---

## 1. Project Overview

A simple **Sales Management System** for a **General Trading Business**. It helps manage **products, customers, sales, stock, and invoices** through a simple **web-based interface**.

**Main goal:** to build a basic Sales Management System using **Layered Architecture** and **RESTful APIs**.

**What the system lets a user do**

| # | Capability |
|---|------------|
| 1 | Manage **products** and **customers** |
| 2 | Create **sales invoices** with **several products** |
| 3 | **Deduct the stock automatically** after a successful sale |
| 4 | **View** the invoice details |
| 5 | **Print** the invoice |
| 6 | See a **dashboard** with the main totals |

---

## 2. Features at a Glance

| Module | What it does |
|--------|--------------|
| **Product Management** | Add, view, update, and delete products. Manage purchase price, selling price, and current stock |
| **Customer Management** | Add, view, update, and delete customers. Store phone, email, address, and opening balance |
| **Sales Management** | Create invoices, select the customer, add multiple products, and calculate total, discount, and net amount |
| **Stock Management** | Check the stock before a sale, deduct it after a sale, and use database transactions |
| **Invoice Management** | View invoice details and print the invoice |
| **Dashboard** | Show the **total products**, **total customers**, and **total sales** |

---

## 3. Technology Stack

| Technology | Purpose |
|------------|---------|
| **C#** | Backend programming language |
| **ASP.NET Core Web API** | API development |
| **.NET 10** | Development framework |
| **Entity Framework Core** | ORM (object-relational mapper) |
| **SQL Server** | Database |
| **HTML5** | Frontend structure |
| **CSS3** | Styling |
| **Bootstrap 5.3.3** | Responsive UI |
| **JavaScript** | API integration and frontend logic |
| **Visual Studio** | Development IDE |

---

## 4. Architecture

The project follows a **Layered Architecture** to **separate responsibilities** and keep the code organized.

### Solution structure

```text
SalesManagement
│
├── SalesManagement.API
│   ├── Controllers
│   └── Program.cs
│
├── SalesManagement.BLL
│   └── Services
│
├── SalesManagement.DAL
│   ├── Data
│   └── Repositories
│
├── SalesManagement.Model
│   ├── Entities
│   └── DTOs
│
└── SalesManagement.UI
    ├── index.html
    ├── css
    │   └── style.css
    └── js
        └── app.js
```

### Layer responsibilities

| Layer | Responsibility |
|-------|----------------|
| **API** | Handles **HTTP requests and responses** through controllers |
| **BLL** | Contains the **business logic** and the **service classes** |
| **DAL** | Handles **database operations** with Entity Framework Core and repositories |
| **Model** | Contains the **entity classes** and the **DTOs** |
| **UI** | Provides the **user interface** with HTML, CSS, Bootstrap, and JavaScript |

### How a request travels

```
Browser (SalesManagement.UI: HTML, CSS, JavaScript)
        │  fetch() HTTP request (JSON)
        ▼
SalesManagement.API   (controllers)
        │
        ▼
SalesManagement.BLL   (services: business rules, stock validation)
        │
        ▼
SalesManagement.DAL   (repositories, Unit of Work, EF Core DbContext)
        │
        ▼
SQL Server database
        │
        ▼  the response goes back up the same path as JSON
```

**Example: creating a sale** (`POST /api/Sales`)

| Step | Layer | What happens |
|------|-------|--------------|
| 1 | UI | The user fills in the invoice and clicks **Save**. JavaScript sends the data with `fetch` |
| 2 | API | `SalesController` receives the **DTO** |
| 3 | BLL | The sale service **validates the stock** and calculates the amounts |
| 4 | DAL | The repositories save the **sale**, the **sale details**, and the **new stock**, inside a **transaction** |
| 5 | API | A success (or an error) response is returned |
| 6 | UI | The screen shows the invoice or the message |

---

## 5. Design Patterns and Concepts

| Pattern or concept | Role in the project |
|--------------------|---------------------|
| **Layered Architecture** | API, BLL, DAL, Model, and UI have separate jobs |
| **Repository Pattern** | Hides the database queries behind repository classes |
| **Generic Repository Pattern** | **One reusable repository** for all entities (`GenericRepository<T>`) |
| **Unit of Work Pattern** | Groups the repositories and **saves all changes together** |
| **Dependency Injection** | Classes **receive** their dependencies (services, repositories, and the Unit of Work) |
| **Data Transfer Objects (DTOs)** | Objects that carry **only the needed data** between the UI, API, and BLL, instead of exposing the entities |
| **Entity Framework Core** | Maps C# classes to database tables and runs the queries |
| **Database Transactions** | Make several changes succeed **together or not at all** (important for a sale and its stock) |
| **RESTful API** | Uses HTTP methods (`GET`, `POST`, `PUT`, `DELETE`) on resource URLs |

### Why DTOs?

| Without DTOs | With DTOs |
|--------------|-----------|
| The API exposes the **entity** with every property | The API exposes **only the fields that are needed** |
| A change in the database model **breaks the API** | The API stays **stable** |
| Hard to add calculated or combined data | Easy (for example the **invoice view**, with the customer name and the product names) |

**DTOs (Illustrative)**
```csharp
public class CreateSaleDto
{
    public int CustomerId { get; set; }
    public decimal Discount { get; set; }
    public List<CreateSaleItemDto> Items { get; set; } = new();
}

public class CreateSaleItemDto
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

---

## 6. Database Entities

| Entity | Description |
|--------|-------------|
| **Product** | Stores the **product information** and the **current stock** |
| **Customer** | Stores the **customer information** |
| **Sale** | Stores the **invoice and sales information** |
| **SaleDetails** | Stores the **individual products** included in a sale |

### Relationships

```
Customer (1) ────< Sale (1) ────< SaleDetails >──── (1) Product
```

| Relationship | Type |
|--------------|------|
| Customer → Sale | One-to-Many |
| Sale → SaleDetails | One-to-Many |
| Product → SaleDetails | One-to-Many |

### Typical columns (Illustrative, confirm with the entity classes)

| Entity | Typical properties |
|--------|--------------------|
| **Product** | `Id`, `Name`, `PurchasePrice`, `SellingPrice`, `CurrentStock` |
| **Customer** | `Id`, `Name`, `Phone`, `Email`, `Address`, `OpeningBalance` |
| **Sale** | `Id`, `InvoiceNumber`, `CustomerId` (FK), `SaleDate`, `TotalAmount`, `Discount`, `NetAmount` |
| **SaleDetails** | `Id`, `SaleId` (FK), `ProductId` (FK), `Quantity`, `UnitPrice`, `TotalPrice` |

---

## 7. Features in Detail

### 7.1 Product Management

| Function | Details |
|----------|---------|
| Add | Create a new product |
| View | List all products |
| Update | Change the product information |
| Delete | Remove a product |
| Prices | Manage the **purchase price** and the **selling price** |
| Stock | Maintain the **current stock quantity** |

### 7.2 Customer Management

| Function | Details |
|----------|---------|
| Add | Create a new customer |
| View | See the customer information |
| Update | Change the customer information |
| Delete | Remove a customer |
| Stored data | **Phone, email, address, and opening balance** |

### 7.3 Sales Management

| Function | Details |
|----------|---------|
| Create | Create a new **sales invoice** |
| Customer | **Select** the customer |
| Items | Add **multiple products** to one invoice |
| Input | Enter the **quantity** and the **unit price** of each product |
| Calculation | Calculate the **total amount** automatically |
| Discount | Apply a **discount** |
| Net amount | Calculate the **net amount** |
| Save | Save the **sales information** and the **invoice details** |

### 7.4 Stock Management

| Rule | Details |
|------|---------|
| **Current stock** | Kept in the **Product** table |
| **Validation** | The **available stock is checked** before the sale is completed |
| **Prevention** | A sale is **not allowed** when the stock is not sufficient |
| **Deduction** | After a **successful sale**, the stock is **deducted automatically** |
| **Consistency** | **Database transactions** keep the sale and the stock update **together** |

### 7.5 Invoice Management

| Function | Details |
|----------|---------|
| View | See the **invoice details** |
| Header | **Invoice number, customer, and sale date** |
| Items | **Product name, quantity, unit price, and total price** |
| Summary | **Total amount, discount, and net amount** |
| Print | **Print** the invoice with the browser's print function |

### 7.6 Dashboard

The dashboard shows **three summary cards**, loaded **dynamically from the Web API**:

| Card | Meaning |
|------|---------|
| **Total Products** | The number of products |
| **Total Customers** | The number of customers |
| **Total Sales** | The number of sales |

---

## 8. The Sale Workflow

### Calculation (Illustrative example)

| Product | Quantity | Unit price | Total price |
|---------|---------:|-----------:|------------:|
| Product A | 2 | 500 | 1000 |
| Product B | 1 | 300 | 300 |
| **Total amount** | | | **1300** |
| Discount | | | 100 |
| **Net amount** | | | **1200** |

```
Total Amount = sum of (Quantity × Unit Price) of every item
Net Amount   = Total Amount - Discount
```

### Stock check and deduction (Illustrative example)

| Product | Stock before | Quantity sold | Result | Stock after |
|---------|-------------:|--------------:|--------|------------:|
| Product A | 10 | 2 | Enough stock, sale allowed | 8 |
| Product B | 5 | 1 | Enough stock, sale allowed | 4 |
| Product C | 3 | 5 | **Not enough stock, sale rejected** | 3 (unchanged) |

### Sale process

```
1. The user selects the customer and adds the products (quantity and unit price)
        ↓
2. The total amount, discount, and net amount are calculated
        ↓
3. Begin a database transaction
        ↓
4. For every product: is the available stock enough?
        ├── No  ->  stop, roll back, and return an "insufficient stock" message
        └── Yes ->  continue
        ↓
5. Save the Sale and its SaleDetails
        ↓
6. Deduct the sold quantity from each product's current stock
        ↓
7. Commit the transaction
        ↓
8. The invoice can be viewed and printed
```

### Why a transaction?

The sale, its items, and the stock deduction are **one unit of work**. If any step fails, **everything is rolled back**, so the data never ends up half saved (for example a sale saved while the stock was not deducted).

### Service code (Illustrative)

```csharp
public async Task<Sale> CreateSaleAsync(CreateSaleDto dto)
{
    await _unitOfWork.BeginTransactionAsync();
    try
    {
        var sale = new Sale
        {
            CustomerId = dto.CustomerId,
            SaleDate   = DateTime.Now,
            Discount   = dto.Discount
        };

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId)
                          ?? throw new InvalidOperationException("Product not found.");

            // Stock validation
            if (product.CurrentStock < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for {product.Name}.");
            }

            // Stock deduction
            product.CurrentStock -= item.Quantity;

            var lineTotal = item.Quantity * item.UnitPrice;
            total += lineTotal;

            sale.SaleDetails.Add(new SaleDetail
            {
                ProductId  = item.ProductId,
                Quantity   = item.Quantity,
                UnitPrice  = item.UnitPrice,
                TotalPrice = lineTotal
            });
        }

        sale.TotalAmount = total;
        sale.NetAmount   = total - dto.Discount;

        await _unitOfWork.Sales.AddAsync(sale);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        return sale;
    }
    catch
    {
        await _unitOfWork.RollbackAsync();        // nothing is saved
        throw;
    }
}
```

---

## 9. API Reference

| Item | Value |
|------|-------|
| **API base URL** | `https://localhost:7212/api` |
| **Swagger URL** | `https://localhost:7212/swagger` |

### Main API endpoints

| HTTP method | Endpoint | Purpose |
|-------------|----------|---------|
| GET | `/api/Products` | Get all products |
| POST | `/api/Products` | Add a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |
| GET | `/api/Customers` | Get all customers |
| POST | `/api/Customers` | Add a customer |
| PUT | `/api/Customers/{id}` | Update a customer |
| DELETE | `/api/Customers/{id}` | Delete a customer |
| GET | `/api/Sales` | Get all sales |
| POST | `/api/Sales` | Create a sale |
| GET | `/api/SaleDetails/sale/{saleId}` | Get the invoice details by Sale ID |

### Example: create a sale (Illustrative)

**Request:** `POST /api/Sales`
```json
{
  "customerId": 1,
  "discount": 100,
  "items": [
    { "productId": 1, "quantity": 2, "unitPrice": 500 },
    { "productId": 2, "quantity": 1, "unitPrice": 300 }
  ]
}
```

**Success response:** the created sale, with the total amount `1300`, the discount `100`, and the net amount `1200`.

**Insufficient stock:** an **error response** with a message such as `Insufficient stock for Product C.`, and **nothing is saved**.

---

## 10. Frontend and API Integration

The frontend communicates with the ASP.NET Core Web API through the **JavaScript Fetch API**.

### Frontend files

| File | Purpose |
|------|---------|
| `index.html` | The page structure (dashboard, products, customers, sales, and invoice) with Bootstrap |
| `css/style.css` | The custom styling |
| `js/app.js` | The frontend logic and **all API calls** |

### API base URL

The API address is **configured in one place** in the JavaScript:

```javascript
const API_BASE_URL = "https://localhost:7212/api";
```

### Loading data (Illustrative)

```javascript
async function loadProducts() {
    const response = await fetch(`${API_BASE_URL}/Products`);

    if (!response.ok) {
        throw new Error("Failed to load products.");
    }

    const products = await response.json();
    // render the products in the table
}

async function createSale(sale) {
    const response = await fetch(`${API_BASE_URL}/Sales`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(sale)
    });

    if (!response.ok) {
        // show the error message returned by the API (for example, insufficient stock)
    }
}
```

The frontend **dynamically loads** the **products, customers, sales, and dashboard** information from the backend.

### Invoice printing

The invoice view uses the **browser's print function**, so the user can print the invoice or save it as a PDF.

---

## 11. Final Testing

The following functions were **tested successfully**:

| # | Function | Result |
|---|----------|--------|
| 1 | Product Add | Pass |
| 2 | Product Edit | Pass |
| 3 | Product Delete | Pass |
| 4 | Customer Add | Pass |
| 5 | Customer Edit | Pass |
| 6 | Customer Delete | Pass |
| 7 | Create New Sale | Pass |
| 8 | Add Multiple Products to One Invoice | Pass |
| 9 | Total Amount Calculation | Pass |
| 10 | Discount Calculation | Pass |
| 11 | Net Amount Calculation | Pass |
| 12 | Automatic Stock Deduction | Pass |
| 13 | Stock Availability Validation | Pass |
| 14 | Invoice Details View | Pass |
| 15 | Invoice Print Preview | Pass |
| 16 | Dashboard Data Display | Pass |

**Testing result:** all tested functions work as expected.

### Extra test ideas (suggestions)

| Test | Expected |
|------|----------|
| Sell **exactly the available stock** | The sale is allowed and the stock becomes `0` |
| Sell **one more than the available stock** | The sale is rejected |
| **Discount larger than the total** | Rejected, or handled with a clear message |
| **Quantity `0` or negative**, or a negative price | Rejected |
| Delete a **product or customer that is used in a sale** | Blocked or handled with a clear message |
| **Two sales of the same product** at the same time | The stock stays correct |
| A sale that **fails halfway** | **Nothing is saved**, and the stock is unchanged (transaction) |

---

## 12. How to Run the Project

### Step 1: Open the backend

Open **`SalesManagement.API`** in Visual Studio.

### Step 2: Configure the database

Check the **SQL Server connection string** in **`appsettings.json`**, and make sure the database connection is configured correctly.

### Step 3: Run the API

Run the **`SalesManagement.API`** project, and open **Swagger**:

```text
https://localhost:7212/swagger
```

### Step 4: Run the frontend

Open the following file in a browser **using a local development server**:

```text
SalesManagement.UI/index.html
```

**Make sure the API is running before using the frontend.**

### Order to remember

```
Database configured  ->  API running  ->  Frontend opened (through a local server)
```

---

## 13. Troubleshooting

| Problem | Possible cause and fix |
|---------|------------------------|
| The frontend shows **no data** | The **API is not running**, or `API_BASE_URL` is wrong |
| Browser console shows a **CORS error** | The API must **allow the frontend's address** (origin). Check the CORS settings in `Program.cs` |
| Browser shows a **certificate warning** for `https://localhost:7212` | **Trust the development certificate** (`dotnet dev-certs https --trust`) |
| The **database connection fails** | Check the **connection string** and that **SQL Server** is running |
| A sale is **rejected** | The **stock is not sufficient**, so check the product's current stock |
| **Swagger does not open** | Check that `SalesManagement.API` is the **startup project** and the **port** matches |
| **Delete fails** | The record is **used by a sale**, so it cannot be deleted |

---

## 14. Project Completion Status

| Module | Status |
|--------|--------|
| Product Management | **Completed** |
| Customer Management | **Completed** |
| Sales Management | **Completed** |
| Stock Validation | **Completed** |
| Invoice Details | **Completed** |
| Invoice Print | **Completed** |
| Basic Dashboard | **Completed** |
| Final Testing | **Completed** |

**Project status: Completed**

---

## 15. Possible Future Improvements

These are **suggestions** for extending the project.

| Area | Idea |
|------|------|
| **Customer dues** | Use the **opening balance** and **payments** to track customer dues |
| **Purchases** | Add a **Purchase module** with suppliers, to **increase stock** from purchases |
| **Sales return** | Add **returns**, which increase the stock again |
| **Reports** | Sales reports by date, best-selling products, and stock reports |
| **Security** | **Login** and **roles** (authentication and authorization) |
| **Validation** | Server-side and client-side validation for every form |
| **Paging and search** | For the product, customer, and sale lists |
| **Concurrency** | Protect the stock from **simultaneous sales** (for example with a row version) |
| **Testing** | **Unit tests** for the services |
| **Deployment** | Publish the API and the frontend to a server |

---

## 16. Conclusion

The **Sales Management System** was developed successfully, with the essential functions required for a **small general trading business**: **product and customer management, invoicing with several products, discount and net amount calculation, automatic stock validation and deduction, invoice viewing and printing**, and a **dashboard**.

The project demonstrates the practical use of **ASP.NET Core Web API**, **SQL Server**, **Entity Framework Core**, **Layered Architecture**, the **Repository** and **Unit of Work** patterns, **DTOs**, **database transactions**, **REST API integration**, and **frontend development**.

**Project status: Completed**

**Developed using:** C#, ASP.NET Core Web API, Entity Framework Core, SQL Server, HTML, CSS, Bootstrap, and JavaScript.