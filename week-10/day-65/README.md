# Sales Management System: Development Progress Documentation

**Date:** 20 December 2026  
**Developer:** Dipu Ray  
**Project:** Sales Management System (General Trading Business)  
**API:** ASP.NET Core Web API (.NET 10)  
**Database:** SQL Server (LocalDB)  
**GitHub:** https://github.com/dipu-ray/sales-management-system  
**Status:** Product, Category, Unit, and Inventory modules completed. Next task: Supplier Management.

> **About this document:** the modules, endpoints, database updates, test results, and next task come from the project README. Sections marked **Illustrative** or **Proposed** add code sketches, example data, and suggestions to explain the logic. The real code and column names in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Technology Stack and Architecture](#2-technology-stack-and-architecture)
- [3. Product, Category, and Unit Modules](#3-product-category-and-unit-modules)
- [4. Inventory Management Module](#4-inventory-management-module)
- [5. API Reference](#5-api-reference)
- [6. Database Updates](#6-database-updates)
- [7. Inventory Testing Results](#7-inventory-testing-results)
- [8. Current Development Status](#8-current-development-status)
- [9. Next Development Task: Supplier Management](#9-next-development-task-supplier-management)
- [10. Observations and Open Questions](#10-observations-and-open-questions)
- [Summary](#summary)

---

## 1. Overview

**Work completed in this phase**

| # | Module | Status |
|---|--------|--------|
| 1 | **Product Management** | Completed |
| 2 | **Category Management** | Completed |
| 3 | **Unit Management** | Completed |
| 4 | **Inventory Management** | Completed |

---

## 2. Technology Stack and Architecture

### Technology stack

| Technology | Purpose |
|------------|---------|
| **C#** | Programming language |
| **ASP.NET Core Web API (.NET 10)** | Backend |
| **Entity Framework Core 10** | ORM |
| **SQL Server / LocalDB** | Database |
| **Swagger / OpenAPI** | API documentation and testing |
| **Visual Studio** | IDE |

### Backend architecture

The project follows a **Layered Architecture**.

```text
SalesManagement/
├── SalesManagement.API/
│   └── Controllers/
├── SalesManagement.BLL/
│   └── Services/
├── SalesManagement.DAL/
│   ├── Data/
│   ├── Repositories/
│   └── Migrations/
└── SalesManagement.Model/
    ├── Entities/
    └── DTOs/
```

| Layer | Responsibility |
|-------|----------------|
| **API** | Controllers and HTTP endpoints |
| **BLL** | Business logic and services (validation, stock rules, transactions) |
| **DAL** | DbContext, repositories, and migrations |
| **Model** | Entities and DTOs |

**Design patterns:** **Repository Pattern**, **Generic Repository**, **Unit of Work**, and **Dependency Injection**.

---

## 3. Product, Category, and Unit Modules

### 3.1 Product Management

| Feature | Details |
|---------|---------|
| **Product CRUD APIs** | Create, read, update, and delete products |
| **Category and Unit relationships** | Every product belongs to a **category** and has a **unit** |
| **Category and Unit ID validation** | The given category and unit IDs **must exist** |
| **Product Response DTO** | A response object designed for the API |
| **Names in the response** | The product information includes the **Category name** and the **Unit name** |
| **Validation and error handling** | Invalid input returns a **clear error response** |

**Example product response (Illustrative)**
```json
{
  "id": 3,
  "code": "P-001",
  "name": "Keyboard",
  "categoryId": 1,
  "categoryName": "Electronics",
  "unitId": 1,
  "unitName": "Piece",
  "currentStock": 60
}
```

**Why a response DTO?** The API returns **only what the client needs**, and adds the **category and unit names** so the frontend does not have to look them up by ID.

### 3.2 Category Management

| Feature | Details |
|---------|---------|
| **CRUD APIs** | Create, Read, Update, and Delete categories |
| **Validation** | For example a required name |
| **Product relationship** | **One category has many products** |

### 3.3 Unit Management

| Feature | Details |
|---------|---------|
| **CRUD APIs** | Create, Read, Update, and Delete units |
| **Validation** | For example a required name |
| **Product relationship** | **One unit is used by many products** |

### Relationships

```
Category (1) ────< Product >──── (1) Unit
```

| Relationship | Type |
|--------------|------|
| Category → Product | One-to-Many |
| Unit → Product | One-to-Many |

---

## 4. Inventory Management Module

The Inventory module **tracks every change of a product's stock**, and keeps a **history** of those changes.

### 4.1 Features

| Feature | Description |
|---------|-------------|
| **Stock In API** | **Add** stock (for example a purchase or received goods) |
| **Stock Out API** | **Remove** stock (for example use or issue) |
| **Stock Adjustment API** | **Correct** the stock (for example a count difference, damage, or loss) |
| **Low Stock Products API** | List the products whose stock is **low** (by a threshold) |
| **Product-wise Inventory History API** | The **history of one product** |
| **Stock Ledger API** | A **summary for a period**: opening, in, out, adjustment, and closing |
| **Inventory Transaction DTO** | The object that carries one stock transaction |
| **Stock validation and database transactions** | Rules and **atomic** updates |

### 4.2 Inventory transaction types

| Value | Type | Effect on stock |
|------:|------|-----------------|
| **1** | **Stock In** | **Increases** the stock |
| **2** | **Stock Out** | **Decreases** the stock |
| **3** | **Adjustment** | **Corrects** the stock (an increase or a decrease) |

**Enum (Illustrative)**
```csharp
public enum InventoryTransactionType
{
    StockIn = 1,
    StockOut = 2,
    Adjustment = 3
}
```

### 4.3 How the stock changes

```
Stock In      ->  New Stock = Previous Stock + Quantity
Stock Out     ->  New Stock = Previous Stock - Quantity     (only if enough stock)
Adjustment    ->  New Stock = Previous Stock ± Change
```

Every change **also creates an inventory transaction record**, so the **history and the current stock stay in agreement**.

### 4.4 Business rules

| # | Rule | Why it matters |
|---|------|----------------|
| 1 | The **product must exist** (valid Product ID) | An invalid ID is rejected |
| 2 | **Stock In and Stock Out quantities must be greater than zero** | No zero or negative movements |
| 3 | **Stock Out cannot exceed the available stock** | **Stock never becomes negative** |
| 4 | The **stock update and the history record** happen in **one database transaction** | Both succeed, or neither is saved |
| 5 | The **low stock threshold cannot be negative** | An invalid threshold is rejected |
| 6 | The **ledger date range must be valid** (the start is not after the end) | An invalid range is rejected |

### 4.5 Atomic updates with a transaction (Illustrative)

```csharp
public async Task<InventoryTransactionDto> StockOutAsync(StockOutRequest request)
{
    if (request.Quantity <= 0)
        throw new ArgumentException("Quantity must be greater than zero.");

    await _unitOfWork.BeginTransactionAsync();
    try
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId)
                      ?? throw new KeyNotFoundException("Product not found.");

        // Stock validation
        if (product.CurrentStock < request.Quantity)
            throw new InvalidOperationException("Insufficient stock.");

        var previousStock = product.CurrentStock;
        product.CurrentStock -= request.Quantity;                    // update the stock

        await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction   // record the history
        {
            ProductId       = product.Id,
            TransactionType = InventoryTransactionType.StockOut,
            Quantity        = request.Quantity,
            PreviousStock   = previousStock,
            NewStock        = product.CurrentStock,
            TransactionDate = DateTime.Now,
            Note            = request.Note
        });

        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();                             // both saved together
        return /* the transaction DTO */;
    }
    catch
    {
        await _unitOfWork.RollbackAsync();                           // nothing is saved
        throw;
    }
}
```

**Why a transaction?** If the stock was reduced but the history record failed, the **history and the stock would disagree**. The transaction prevents that.

### 4.6 The Stock Ledger

The **ledger** summarizes the stock movements of a product for a period.

```
Closing Stock = Opening Stock + Total Stock In - Total Stock Out + Total Adjustment
```

| Part | Meaning |
|------|---------|
| **Opening Stock** | The stock **at the start** of the period |
| **Total Stock In** | The sum of the Stock In quantities in the period |
| **Total Stock Out** | The sum of the Stock Out quantities in the period |
| **Total Adjustment** | The net effect of the adjustments in the period |
| **Closing Stock** | The stock **at the end** of the period (it equals the product's current stock at the end) |

**Check query (Illustrative, adjust the names)**
```sql
SELECT
    SUM(CASE WHEN TransactionType = 1 THEN Quantity ELSE 0 END) AS TotalStockIn,
    SUM(CASE WHEN TransactionType = 2 THEN Quantity ELSE 0 END) AS TotalStockOut,
    SUM(CASE WHEN TransactionType = 3 THEN Quantity ELSE 0 END) AS TotalAdjustment
FROM InventoryTransactions
WHERE ProductId = 3
  AND TransactionDate >= @FromDate
  AND TransactionDate <  @ToDate;
```

### 4.7 Low stock

| Item | Details |
|------|---------|
| **Endpoint** | `GET /api/Inventory/low-stock?threshold=10` |
| **Meaning** | Products whose stock is **at or below the threshold** (confirm whether the comparison is "less than" or "less than or equal") |
| **Validation** | A **negative threshold** is rejected |
| **Use** | A **reorder list** of the products that need purchasing |

---

## 5. API Reference

### Important endpoints

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/Product` | Get products |
| POST | `/api/Product` | Create a product |
| GET | `/api/Category` | Get categories |
| GET | `/api/Unit` | Get units |
| GET | `/api/Inventory` | Get the inventory history |
| GET | `/api/Inventory/product/{productId}` | Product-wise history |
| POST | `/api/Inventory/stock-in` | Stock In |
| POST | `/api/Inventory/stock-out` | Stock Out |
| POST | `/api/Inventory/adjust` | Stock Adjustment |
| GET | `/api/Inventory/low-stock?threshold=10` | Low stock products |
| GET | `/api/Inventory/ledger` | Stock Ledger |

> The product, category, and unit also have **update and delete** endpoints (the CRUD APIs). The routes are written in the **singular** form (`/api/Product`).

### Example requests (Illustrative, adjust to the real DTOs)

**Stock In**
```http
POST /api/Inventory/stock-in
```
```json
{
  "productId": 3,
  "quantity": 5,
  "note": "New stock received"
}
```

**Stock Out**
```http
POST /api/Inventory/stock-out
```
```json
{
  "productId": 3,
  "quantity": 2,
  "note": "Issued to the shop"
}
```

**Stock Adjustment**
```http
POST /api/Inventory/adjust
```
```json
{
  "productId": 3,
  "quantity": 8,
  "note": "Stock count correction"
}
```

**Ledger**
```http
GET /api/Inventory/ledger?productId=3&fromDate=2026-12-01&toDate=2026-12-20
```

### Using `Sales.http` style tests (Illustrative)

```http
@baseUrl = https://localhost:7212/api

### Low stock products
GET {{baseUrl}}/Inventory/low-stock?threshold=10

### Product history
GET {{baseUrl}}/Inventory/product/3
```

---

## 6. Database Updates

| # | Update |
|---|--------|
| 1 | **Category** and **Unit** tables added |
| 2 | **Product relationships** with Category and Unit added |
| 3 | **`InventoryTransactions`** table added |
| 4 | **Foreign keys and indexes** configured |
| 5 | **EF Core migrations** applied successfully |

### The tables and their links

```
Categories (1) ────< Products >──── (1) Units
                        │
                        └────< InventoryTransactions
```

| Table | Purpose | Typical columns (Illustrative) |
|-------|---------|-------------------------------|
| **Categories** | Product categories | `Id`, `Name`, `Description`, `IsActive` |
| **Units** | Units of measure | `Id`, `Name`, `ShortName`, `IsActive` |
| **Products** | Products | `Id`, `Code`, `Name`, `CategoryId` (FK), `UnitId` (FK), prices, `CurrentStock` |
| **InventoryTransactions** | **One row for every stock change** | `Id`, `ProductId` (FK), `TransactionType`, `Quantity`, `PreviousStock`, `NewStock`, `TransactionDate`, `Note` |

| Configuration | Purpose |
|---------------|---------|
| **Foreign keys** | Link the products to their category and unit, and the transactions to their product |
| **Indexes** | Keep the lookups fast (for example by product and by date) |
| **Migrations** | Applied successfully with EF Core |

---

## 7. Inventory Testing Results

Tested with **Swagger UI**.

**Test product:** **Keyboard** (ID: `3`, Code: `P-001`)

| Operation | Previous stock | Change | New stock |
|-----------|---------------:|-------:|----------:|
| **Stock In** | 49 | **+5** | **54** |
| **Stock Out** | 54 | **−2** | **52** |
| **Adjustment** | 52 | **+8** | **60** |

### Verified Stock Ledger

| Ledger item | Value |
|-------------|------:|
| **Opening Stock** | 49 |
| **Total Stock In** | 5 |
| **Total Stock Out** | 2 |
| **Total Adjustment** | 8 |
| **Closing Stock** | **60** |

**Check:** `49 + 5 − 2 + 8 = 60`, which equals the product's **current stock** after the three operations. The **ledger agrees with the stock**.

```
49  ──(+5 Stock In)──>  54  ──(−2 Stock Out)──>  52  ──(+8 Adjustment)──>  60
```

### Additional tests

| Test | Expected result | Result |
|------|-----------------|--------|
| **Insufficient stock validation** (Stock Out above the available stock) | **Rejected** with a clear message, and the stock is unchanged | Passed |
| **Invalid Product ID handling** | **Not found** or a validation error | Passed |
| **Negative threshold validation** (low stock) | **Rejected** | Passed |
| **Invalid ledger date range validation** | **Rejected** | Passed |
| **Successful API responses** | A correct response for valid requests | Passed |
| **Error handling** | Clear error responses | Passed |

### Test checklist

| Check | Result |
|-------|--------|
| Stock In increases the stock and creates a history record | Verified |
| Stock Out decreases the stock and creates a history record | Verified |
| Adjustment corrects the stock and creates a history record | Verified |
| The **ledger** matches the stock (opening + in − out + adjustment = closing) | Verified |
| Low stock, product history, and ledger APIs return correct data | Verified |
| Validation and error handling | Verified |

---

## 8. Current Development Status

| Module | Status |
|--------|--------|
| Product | **Completed** |
| Category | **Completed** |
| Unit | **Completed** |
| Inventory | **Completed** |

---

## 9. Next Development Task: Supplier Management

**First step:** **review what already exists** before continuing the implementation.

| # | Review item | What to check |
|---|-------------|---------------|
| 1 | **Supplier entity** | The properties, the required fields, and the relationships |
| 2 | **Repository** | That it follows the generic repository and Unit of Work pattern |
| 3 | **Service** | The business rules and the validation |
| 4 | **Controller** | The endpoints and the responses |
| 5 | **Database structure** | The table, the columns, the indexes, and the migration |

### Planned scope (Proposed)

| Area | Details |
|------|---------|
| **Supplier CRUD** | Create, read, update, and delete suppliers |
| **Validation** | Required name, valid phone and email format, **duplicate check** |
| **DTOs** | Create, update, and response DTOs |
| **Deleting** | Block deleting a supplier that has **purchases** (or deactivate it) |
| **Future links** | **Purchases** (stock in from a supplier) and the **supplier due** |

**Endpoints (Proposed)**

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/Supplier` | List the suppliers |
| GET | `/api/Supplier/{id}` | One supplier |
| POST | `/api/Supplier` | Create a supplier |
| PUT | `/api/Supplier/{id}` | Update a supplier |
| DELETE | `/api/Supplier/{id}` | Delete (or deactivate) a supplier |

---

## 10. Observations and Open Questions

| # | Observation or question | Why it matters |
|---|-------------------------|----------------|
| 1 | **Adjustment input:** does the adjust endpoint take the **change** (for example `+8`) or the **new stock quantity** (for example `60`)? | The ledger and the validation depend on it. Document it clearly in Swagger |
| 2 | **Sales, purchases, and returns also change stock.** Do they **create inventory transactions** too? | For a **complete history and ledger**, every stock change should appear in the inventory history |
| 3 | **Low stock comparison:** "at or below" or "below" the threshold? | The result of the list depends on it |
| 4 | **Concurrent changes:** two stock-out requests at the same time | Protect the stock (for example with a **row version**) so it cannot become negative |
| 5 | **Route names** are now **singular** (`/api/Product`) | Earlier notes used plural names. Keep the **frontend** and the **`.http` files** in line with the real routes |
| 6 | **Paging** for the inventory history and the ledger | These lists grow quickly, so consider **pagination** |

---

## Summary

- The **Product, Category, Unit, and Inventory** modules are **completed** in the Sales Management System (ASP.NET Core Web API, EF Core, SQL Server, Layered Architecture).
- **Product** has CRUD APIs, **category and unit relationships** with ID validation, and a **response DTO** that includes the **category and unit names**.
- **Inventory** provides **Stock In, Stock Out, Adjustment, Low Stock, Product History, and Stock Ledger** APIs. Every stock change creates a record in the **`InventoryTransactions`** table, and the update runs in a **database transaction** with stock validation (no negative stock).
- Transaction types: **1 Stock In, 2 Stock Out, 3 Adjustment**.
- **Testing in Swagger** (Keyboard, ID 3): `49 → +5 → 54 → −2 → 52 → +8 → 60`. The **ledger** was verified: opening 49, in 5, out 2, adjustment 8, closing **60**. Validation tests (insufficient stock, invalid product ID, negative threshold, invalid date range) passed.
- **Next:** **Supplier Management**, starting with a **review** of the existing entity, repository, service, controller, and database structure.