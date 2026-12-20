# Sales Management System: Development Progress Documentation

**Date:** 20 December 2026  
**Developer:** Dipu Ray  
**Project:** Sales Management System (General Trading Business)  
**API:** ASP.NET Core Web API (.NET 10)  
**Database:** SQL Server (LocalDB)  
**GitHub:** https://github.com/dipu-ray/sales-management-system  
**Status:** Product, Category, Unit, and Inventory modules completed.

> **About this document:** the modules, endpoints, database updates, test results, and next task come from the project README. Sections marked **Illustrative** or **Proposed** add code sketches, example data, and suggestions to explain the logic. The real code and column names in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Product, Category, and Unit Modules](#2-product-category-and-unit-modules)
- [3. Inventory Management Module](#3-inventory-management-module)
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

## 2. Product, Category, and Unit Modules

### 2.1 Product Management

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

### 2.2 Category Management

| Feature | Details |
|---------|---------|
| **CRUD APIs** | Create, Read, Update, and Delete categories |
| **Validation** | For example a required name |
| **Product relationship** | **One category has many products** |

### 2.3 Unit Management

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

## 3. Inventory Management Module

The Inventory module **tracks every change of a product's stock**, and keeps a **history** of those changes.

### 3.1 Features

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

### 3.2 Inventory transaction types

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

### 3.3 How the stock changes

```
Stock In      ->  New Stock = Previous Stock + Quantity
Stock Out     ->  New Stock = Previous Stock - Quantity     (only if enough stock)
Adjustment    ->  New Stock = Previous Stock ± Change
```

Every change **also creates an inventory transaction record**, so the **history and the current stock stay in agreement**.

### 3.4 Business rules

| # | Rule | Why it matters |
|---|------|----------------|
| 1 | The **product must exist** (valid Product ID) | An invalid ID is rejected |
| 2 | **Stock In and Stock Out quantities must be greater than zero** | No zero or negative movements |
| 3 | **Stock Out cannot exceed the available stock** | **Stock never becomes negative** |
| 4 | The **stock update and the history record** happen in **one database transaction** | Both succeed, or neither is saved |
| 5 | The **low stock threshold cannot be negative** | An invalid threshold is rejected |
| 6 | The **ledger date range must be valid** (the start is not after the end) | An invalid range is rejected |

### 3.5 Atomic updates with a transaction (Illustrative)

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

### 3.6 The Stock Ledger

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

### 3.7 Low stock

| Item | Details |
|------|---------|
| **Endpoint** | `GET /api/Inventory/low-stock?threshold=10` |
| **Meaning** | Products whose stock is **at or below the threshold** (confirm whether the comparison is "less than" or "less than or equal") |
| **Validation** | A **negative threshold** is rejected |
| **Use** | A **reorder list** of the products that need purchasing |

---

## Summary

- The **Product, Category, Unit, and Inventory** modules are **completed** in the Sales Management System (ASP.NET Core Web API, EF Core, SQL Server, Layered Architecture).
- **Product** has CRUD APIs, **category and unit relationships** with ID validation, and a **response DTO** that includes the **category and unit names**.
- **Inventory** provides **Stock In, Stock Out, Adjustment, Low Stock, Product History, and Stock Ledger** APIs. Every stock change creates a record in the **`InventoryTransactions`** table, and the update runs in a **database transaction** with stock validation (no negative stock).
- Transaction types: **1 Stock In, 2 Stock Out, 3 Adjustment**.
- **Testing in Swagger** (Keyboard, ID 3): `49 → +5 → 54 → −2 → 52 → +8 → 60`. The **ledger** was verified: opening 49, in 5, out 2, adjustment 8, closing **60**. Validation tests (insufficient stock, invalid product ID, negative threshold, invalid date range) passed.