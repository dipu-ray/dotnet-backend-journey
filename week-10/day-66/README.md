# Sales Management System: Daily Development Documentation

**Date:** 21 December 2026  
**Phase:** Phase 01, Backend Foundation  
**Focus:** Entity Validation, Database Review, Repository Review, and Sales API Validation  
**Backend technology:** C#, ASP.NET Core, Entity Framework Core, SQL Server  
**Architecture:** Layered Architecture, Repository Pattern, and Unit of Work  
**Build:** Successful, 0 failed projects

> **About this document:** the work, the test results, and the pending tasks come from today's development notes. Sections marked **Illustrative** or **Proposed** add code sketches, example data, and suggestions to explain the logic. The real code and the real settings (for example, the maximum lengths) may differ, so confirm them against the source.

## Table of Contents
- [1. Summary of Today's Work](#1-summary-of-todays-work)
- [2. Entity Validation Review](#2-entity-validation-review)
- [3. Database Schema and Migration Review](#3-database-schema-and-migration-review)
- [4. Repository and Unit of Work Review](#4-repository-and-unit-of-work-review)
- [5. Sales API Development and Validation](#5-sales-api-development-and-validation)
- [6. Sales API Testing](#6-sales-api-testing)
- [7. Successful Sale Creation Test](#7-successful-sale-creation-test)
- [8. Build Status](#8-build-status)

---

## 1. Summary of Today's Work

| # | Area | Result |
|---|------|--------|
| 1 | **Entity validation** review and updates | Completed |
| 2 | **Database schema and migration** review | Completed, schema verification **successful** |
| 3 | **Repository and Unit of Work** review | Completed, **no changes needed** |
| 4 | **Sales API** DTO, controller, and service review, with a **duplicate invoice check** added | Completed |
| 5 | **Sales API testing** in Swagger | **6 tests passed** |
| 6 | **Build** | **Successful** |

---

## 2. Entity Validation Review

The validation of the important entities of the project was reviewed, and the necessary updates were made.

### Reviewed entities

| Group | Entities |
|-------|----------|
| **Master data** | Product, Category, Unit, Customer, Supplier |
| **Sales** | Sale, SaleDetails, SalePayment, SaleReturn, SaleReturnDetail |
| **Purchase** | Purchase, PurchaseDetail, PurchasePayment, PurchaseReturn, PurchaseReturnDetail |
| **Inventory** | InventoryTransaction |
| **Ledgers** | CustomerCreditTransaction, SupplierCreditTransaction, SupplierLedgerAdjustment |

### Main validation work

| Validation | Purpose | Example |
|------------|---------|---------|
| **Required field** | A mandatory value cannot be empty | A product name, an invoice number |
| **String length** | Limits the size of text | A product code up to 50 characters, notes up to a maximum |
| **Numeric range** | Keeps numbers in a valid range | Quantity above zero, price not negative |
| **Decimal field** | Money and quantity fields have the right **precision** | `decimal(18,2)` |
| **Transaction type and status range** | An enum value must be **one of the allowed values** | Inventory transaction type `1` to `3` |

### Illustrative example

```csharp
public class Product
{
    [Required, StringLength(50)]
    public string ProductCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal SellingPrice { get; set; }
}

public class InventoryTransaction
{
    [EnumDataType(typeof(InventoryTransactionType))]      // only a defined type is accepted
    public InventoryTransactionType TransactionType { get; set; }

    [Range(0.01, 999999999)]
    public decimal Quantity { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}
```

### Where validation happens

| Level | What it checks | Why it matters |
|-------|----------------|----------------|
| **Entity and database** | Required, length, range, precision, unique indexes | The **last line of defense**. The database stays valid even if other checks are skipped |
| **DTO (API input)** | The shape and the values of the request | Rejects bad requests **early**, with a clear message |
| **Service (business rules)** | Existence checks, stock availability, duplicates, calculations | Rules that **depend on other data** |

---

## 3. Database Schema and Migration Review

The database structure and the entity configuration were verified.

### Completed

| # | Work item | Status |
|---|-----------|--------|
| 1 | **Foreign key delete behavior** verification | Done |
| 2 | **Unique index** creation and verification | Done |
| 3 | **Unique constraint** on **ProductCode**, the **Sales InvoiceNumber**, and the **Purchase InvoiceNumber** | Done |
| 4 | **Maximum length** configuration of the **Notes** field | Done |
| 5 | Necessary **EF Core migration** created and **applied** | Done |

**Result:** the **database schema verification was successful**.

### Foreign key delete behavior

The delete behavior decides **what happens to related rows when a parent row is deleted**.

| Behavior | Meaning | Typical use |
|----------|---------|-------------|
| **Restrict** (or No Action) | The delete is **blocked** if related rows exist | Records with **history** (a customer with sales, a product with transactions) |
| **Cascade** | The related rows are **deleted too** | **Detail** rows that make no sense alone |
| **Set Null** | The reference is **cleared** | Optional links |

**Check (Illustrative)**
```sql
SELECT
    fk.name                          AS ForeignKey,
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable,
    fk.delete_referential_action_desc    AS DeleteBehavior
FROM sys.foreign_keys fk
ORDER BY ChildTable;
```

### Unique constraints

| Field | Table | Why it must be unique |
|-------|-------|-----------------------|
| **ProductCode** | Products | One code identifies one product |
| **InvoiceNumber** | Sales | One invoice number identifies one sale |
| **InvoiceNumber** | Purchases | One invoice number identifies one purchase |

**Configuration (Illustrative)**
```csharp
modelBuilder.Entity<Product>().HasIndex(p => p.ProductCode).IsUnique();
modelBuilder.Entity<Sale>().HasIndex(s => s.InvoiceNumber).IsUnique();
modelBuilder.Entity<Purchase>().HasIndex(p => p.InvoiceNumber).IsUnique();
modelBuilder.Entity<Sale>().Property(s => s.Notes).HasMaxLength(500);
```

**Why both a database index and a service check?** The **unique index** is the **final guarantee**: even if two requests with the same invoice number arrive at the **same moment**, only one can be saved. The **service check** gives the user a **friendly error message** before the database is reached.

**Check (Illustrative)**
```sql
SELECT OBJECT_NAME(i.object_id) AS TableName, i.name AS IndexName, i.is_unique
FROM sys.indexes i
WHERE i.is_unique = 1
  AND OBJECT_NAME(i.object_id) IN ('Products', 'Sales', 'Purchases');
```

---

## 4. Repository and Unit of Work Review

The following files were reviewed.

| File | Role |
|------|------|
| `IGenericRepository.cs` | The **interface** of the generic repository (common data operations) |
| `GenericRepository.cs` | The **generic implementation** that works for any entity |
| `ICustomerRepository.cs` | The interface for the **customer-specific** operations |
| `CustomerRepository.cs` | The customer repository, which **extends the generic one** |
| `IUnitOfWork.cs` | The interface that groups the repositories and **saves them together** |
| `UnitOfWork.cs` | The implementation of the Unit of Work |

**Result:** the **Repository Pattern and Unit of Work structure were found correct**. **No additional changes were needed.**

```
Service (BLL)
   │  uses
   ▼
IUnitOfWork  ──  IGenericRepository<T>   (common operations for every entity)
   │             ICustomerRepository      (extra operations for customers)
   ▼
DbContext (EF Core)  ->  SQL Server
```

| Concept | Role |
|---------|------|
| **Generic repository** | One reusable class for the common operations (get, add, update, delete) |
| **Specific repository** (for example customers) | Adds **queries that only that entity needs** |
| **Unit of Work** | Shares **one DbContext** and **one save** across the repositories, and supports **transactions** |

---

## 5. Sales API Development and Validation

The **DTO**, the **controller**, and the **service** of the Sales API were reviewed.

### Main validations

| # | Validation | Purpose |
|---|------------|---------|
| 1 | **Invoice Number required** | Every sale has an invoice number |
| 2 | **Customer ID and customer existence check** | The customer must exist |
| 3 | **Duplicate invoice prevention** | An invoice number can be used **only once** |
| 4 | **Product ID validation** | Every product on the sale must exist |
| 5 | **Quantity validation** | Quantities must be valid (above zero) |
| 6 | **Stock availability check** | A sale cannot exceed the available stock |
| 7 | **Server-side product selling price calculation** | The price comes from the **database**, not from the client |
| 8 | **Sale total and net amount calculation** | The totals are calculated by the **server** |

**Added today:** the **duplicate Invoice Number check** in `SaleService`.

### The order of the checks (Illustrative)

```
1. Invoice number present?                  No  ->  400
2. Invoice number already used?             Yes ->  400 (duplicate invoice)
3. Customer ID given and customer exists?   No  ->  400
4. Every product exists?                    No  ->  400
5. Quantities valid (above zero)?           No  ->  400
6. Stock enough for every product?          No  ->  400 (insufficient stock)
7. Prices read from the database
8. Total and net amount calculated on the server
9. Save the sale, its details, and the stock deduction in one transaction
```

**Duplicate invoice check (Illustrative)**
```csharp
if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
    throw new ArgumentException("Invoice number is required.");

if (await _unitOfWork.Sales.InvoiceNumberExistsAsync(request.InvoiceNumber))
    throw new InvalidOperationException("Invoice number already exists.");
```

### Why the server calculates the price and the totals

| If the client sent them | What the system does |
|-------------------------|----------------------|
| A user could **change the price** or the total | The price is read from the **database** (`SellingPrice`), and the totals are **calculated on the server** |
| Wrong or manipulated amounts could be saved | The saved amounts are **always correct** |

---

## 6. Sales API Testing

Tested with **Swagger**.

| # | Test scenario | Expected result | Actual result |
|---|---------------|-----------------|---------------|
| 1 | **Invalid Customer ID** | HTTP 400 | **Passed** |
| 2 | **Valid Sale Creation** | HTTP 200 | **Passed** |
| 3 | **Duplicate Invoice** | HTTP 400 | **Passed** |
| 4 | **Insufficient Stock** | HTTP 400 | **Passed** |
| 5 | **Server-side Price Calculation** | The correct price from the database | **Passed** |
| 6 | **Failed Request Stock Integrity** | **No stock deduction** | **Passed** |

**What test 6 proves:** when a request **fails** (for example because of insufficient stock), the **transaction is rolled back** and the **stock is not changed**. A failed sale never leaves the stock half-updated.

---

## 7. Successful Sale Creation Test

A valid sale was created successfully.

| Information | Value |
|-------------|-------|
| **Invoice Number** | `INV-VALIDATION-002` |
| **Sale ID** | `22` |
| **Customer ID** | `3` |
| **Product** | Keyboard |
| **Product ID** | `3` |
| **Quantity** | `1` |
| **Selling Price** | `700` |
| **Net Amount** | `700` |

### Stock verification

| | Keyboard stock |
|---|---------------:|
| **Before the sale** | **75** |
| Quantity sold | −1 |
| **After the sale** | **74** |

**Calculation:** `1 × 700 = 700`, with no discount, so the **net amount is 700**.

This confirms that the **server-side price calculation** and the **stock deduction** work correctly.

---

## 8. Build Status

| Item | Result |
|------|--------|
| **Build result** | **Successful** |
| **Failed projects** | **0** |