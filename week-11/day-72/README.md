# Sales Management Software
## Daily Development Documentation

**Date:** 28 December 2026  
**Phase:** Phase 05, Purchase Management  
**Project:** SalesManagement  
**Technology:** .NET 10, ASP.NET Core Web API, Entity Framework Core 10, SQL Server

---

## 1. Development Overview

The main work of 28 December was to **audit the existing implementation of the Purchase Management module** and to **identify the schema mismatch in the development/test database**. The work had two parts:

1. **Purchase Management backend code review**
2. **Database schema audit and repair planning**

Phase 05 (Purchase Management) started after Phase 04 (Customer & Supplier) was completed.

---

## 2. Purchase Management: Backend Audit

### 2.1 Files reviewed

| Layer | Files |
|-------|-------|
| **BLL** | `PurchaseService.cs`, `SupplierService.cs` |
| **Model** | `Purchase.cs`, `PurchasePayment.cs`, `CreatePurchaseRequestDto.cs` |
| **DAL** | `ApplicationDbContext.cs` |
| **API** | `PurchaseController.cs` |

### 2.2 Existing features found in the code review

| Feature | Review status |
|---------|---------------|
| Create Purchase | Implemented |
| Purchase Details | Implemented |
| Stock Increase after Purchase | Implemented |
| Supplier Payable Calculation | Implemented |
| Supplier Payment | Implemented |
| Purchase Return | Implemented |
| Stock Reduction after Return | Implemented |
| Purchase Cancellation | Implemented |
| Supplier Ledger Transactions | Implemented |
| Database Transaction Handling | Implemented |
| Duplicate Invoice Validation | Implemented |
| Returnable Quantity Validation | Implemented |
| Row-level Data Locking | Implemented |

> **Note:** these are findings of the **review of existing code**. Not all of this functionality was newly implemented on this day.

### 2.3 PurchaseService audit findings

These points need **further verification or improvement**:

1. Make the **Payment Method validation** stronger.
2. Check the **future-date validation** of the Purchase Date.
3. **Decimal precision** and monetary calculation validation.
4. **Supplier ledger due adjustment** consistency.
5. **Discount allocation and rounding** in a partial Purchase Return.
6. **Performance** of the purchase list retrieval, and the **N+1 query** concern.
7. Consistency of the **`UnitPrice` handling** between the DTO and the service.

### 2.4 SupplierService audit findings

**Existing functionality found**

- Supplier Payable Calculation
- Supplier Payment Adjustment
- Purchase Return Due Adjustment
- Supplier Refund / Advance Handling
- Advance Restoration when a purchase is cancelled
- Supplier Ledger Adjustment

**Needs more verification**

- Whether a transaction is **counted twice** during settlement.
- Whether the **discount allocation** of a partial return is correct.
- **Return history** and the **ordering** of transactions.
- Handling of a **negative supplier balance**.
- **Ledger calculation** consistency.

### 2.5 Entity and database configuration review

Reviewing `Purchase.cs`, `PurchasePayment.cs`, and `ApplicationDbContext.cs` identified:

- **`DateTime.Now` versus UTC** handling of the Purchase Date.
- The **PurchasePayment relationship** configuration.
- **Decimal precision** configuration.
- **Data consistency** between the entities and the DTOs.

---

## 3. Database Schema Audit

### 3.1 Database selected

A separate test database was selected for the repair: **`SalesManagementDB_Test`**

**Decision:** **Option 1, repair the existing database.**

**Database protection rules**

| Database | Rule |
|----------|------|
| `SalesManagementDB` | Must stay **unchanged** |
| `SalesManagementDB_Test2` | Must stay **unchanged** |
| `SalesManagementDB_Test3` | Must stay **unchanged** |
| **`SalesManagementDB_Test`** | The **only** database used for the repair planning |
| Existing test data | Must be **preserved** |

### 3.2 Current tables

`SalesManagementDB_Test` has **13 tables**:

| # | Table | # | Table |
|---|-------|---|-------|
| 1 | `__EFMigrationsHistory` | 8 | `SaleDetails` |
| 2 | `CustomerCreditTransactions` | 9 | `SalePayments` |
| 3 | `Customers` | 10 | `SaleReturnDetails` |
| 4 | `Products` | 11 | `SaleReturns` |
| 5 | `PurchaseDetails` | 12 | `Sales` |
| 6 | `PurchasePayments` | 13 | `SupplierCreditTransactions` |
| 7 | `Purchases` | | |

### 3.3 Missing tables

According to the current EF Core model and migrations, these tables are **missing**:

| Table | Purpose |
|-------|---------|
| `Categories` | Product categories |
| `Units` | Units of measure |
| `InventoryTransactions` | Stock movement history |
| `SupplierLedgerAdjustments` | Supplier ledger adjustments |
| `PurchaseReturns` | Purchase return records |
| `PurchaseReturnDetails` | Purchase return items |
| `CustomerFinancialTransactions` | Customer financial (ledger) transactions |

### 3.4 Missing columns

| Table | Missing column |
|-------|----------------|
| `Products` | `UnitId` |
| `Purchases` | `AdvanceAdjustedAmount` |

### 3.5 Migration history audit

| Item | Count |
|------|------:|
| Migrations in the **project** | **19** |
| Migration records in the database's `__EFMigrationsHistory` | **8** |

**What this means**

- The project's migration history and the database's migration history are **not the same**.
- Some database objects were created, but their **migration records are missing**.
- Running `Update-Database` directly is **not safe**.

**Decision:** a migration will **not** be executed until the **migration history and the database schema are verified**.

### 3.6 Index audit

**Missing unique indexes:** `Products.ProductCode`, `Sales.InvoiceNumber`, `Purchases.InvoiceNumber`, `Units.Name`, `Units.ShortName`.

**Duplicate check before creating the indexes**

| Column | Duplicate records |
|--------|------------------:|
| `Products.ProductCode` | 0 |
| `Sales.InvoiceNumber` | 0 |
| `Purchases.InvoiceNumber` | 0 |

### 3.7 Foreign key audit

Some existing foreign keys have a **DeleteBehavior that does not match** the current EF Core model. Examples: `SaleDetails.ProductId`, `SaleReturns.SaleId`, `SaleReturnDetails.SaleReturnId`, `Sales.CustomerId`.

Also, because of the **missing tables and columns**, some expected relationships **do not exist in the database yet**.

---

## 4. EF Core Migration Review

The project has **19 migrations**:

| Group | Migrations |
|-------|------------|
| **Base** | `InitialCreate`, `ReconstructedSchema` |
| **Catalog and stock** | `AddCategoryAndUnit`, `AddInventoryTransaction` |
| **Purchase** | `AddPurchaseSettlementType`, `AddSupplierLedgerAdjustment`, `AddPurchaseReturn`, `AddPurchaseAdvanceAdjustment`, `AddPurchaseReturnDueAdjustedAmount` |
| **Relationships and indexes** | `UpdateForeignKeyDeleteBehavior`, `AddUniqueIndexes`, `AddUnitUniqueIndexes` |
| **Length constraints** | `AddEntityStringLengthConstraints`, `AddCustomerStringLengthConstraints`, `AddSupplierStringLengthConstraints`, `AddSaleNotesLengthConstraint`, `AddPurchaseNotesLengthConstraint`, `AddSaleReturnNotesLengthConstraint` |
| **Customer ledger** | `AddCustomerFinancialTransaction` |

`ApplicationDbContextModelSnapshot.cs` was also reviewed. Its structure is **consistent with the current model and the migrations**.

However, because the **actual database schema and the migration history do not match**, the **migration execution was postponed**.

---

## 5. SQL Validation Results

Read-only SQL validation was run.

**Confirmed results**

- No duplicate **`ProductCode`**.
- No duplicate **Sales `InvoiceNumber`**.
- No duplicate **Purchase `InvoiceNumber`**.
- The Category validation query failed with `Msg 208, Invalid object name 'Categories'`, because the **`Categories` table is missing**.

**Validation still to be collected**

- The **actual record counts** of Products, Customers, Suppliers, Sales, and Purchases.
- The **actual number of records that break the string length constraints**.
- **Data and relationship validation** for the missing tables, before creating them.

**Database status:** **no `ALTER`, `CREATE`, `DROP`, or migration was executed** in this audit. The database schema and data were **left unchanged**.

---

## 6. Safe Repair Approach (Proposed)

| Step | Action |
|------|--------|
| 1 | Take a **full backup** of `SalesManagementDB_Test` before any change |
| 2 | Collect the **record counts** and the **string length violations** |
| 3 | Compare the **8 recorded migrations** with the **19 project migrations**, and find which objects **already exist** |
| 4 | Generate the SQL of the missing migrations (`dotnet ef migrations script <from> <to>`) and **review it** |
| 5 | Apply the changes in a **data-safe order**: missing tables and columns first, then data fixes, then **indexes and constraints** |
| 6 | **Insert the missing history records** only for changes that are really in the database |
| 7 | Verify with `dotnet ef migrations has-pending-model-changes`, and check the **foreign keys and indexes** |

> Before a **unique index or length constraint** is created, the existing data must be checked, because **violating rows make the change fail**.

---

## 7. Issues and Risks Identified

| No. | Issue | Priority |
|----:|-------|----------|
| 1 | Migration History Mismatch | High |
| 2 | Missing Database Tables | High |
| 3 | Missing Database Columns | High |
| 4 | Foreign Key DeleteBehavior Mismatch | High |
| 5 | Missing Unique Indexes | High |
| 6 | String Length Constraint Validation | Medium |
| 7 | Supplier Ledger Consistency | High |
| 8 | Purchase Return Rounding | Medium |
| 9 | Payment Method Validation | Medium |
| 10 | Purchase Date Validation | Medium |
| 11 | Query Performance Review | Medium |

---

## 8. Work Completed on 28 December

- **Phase 05, Purchase Management** started.
- **Audit** of the existing `PurchaseService` and `SupplierService`.
- **Review** of the purchase-related entities, DTOs, controller, and `DbContext`.
- **Identified** the existing purchase workflow and the supplier ledger logic.
- **Collected** the EF Core migration list, and **reviewed** the model snapshot.
- **Complete schema audit** of `SalesManagementDB_Test`.
- **Identified** the missing tables and columns, and the index and foreign key mismatches.
- **Validated** duplicate invoice numbers and product codes.
- **Chose** the repair strategy, and **decided** to preserve the existing data.

---

## 9. Pending Tasks and Next Steps

To be completed **in this order**:

1. Collect the actual **SQL string-length validation** results.
2. Collect the **record counts** of the test database.
3. Prepare a **data-safe repair plan** for the missing tables and columns.
4. **Resolve the mismatch** between the migration history and the actual schema.
5. After the repair, **verify the EF Core relationships and indexes**.
6. Review the identified `PurchaseService` validation issues, and make the **necessary code corrections**.
7. Verify the **ledger calculation and settlement consistency** of `SupplierService`.
8. **API testing** of the Purchase **Create, Payment, Return, and Cancellation** workflows.
9. **Final verification** of Purchase Management.

---

## 10. Final Development Status

**Phase 05, Purchase Management**

| Item | Status |
|------|--------|
| Existing backend implementation | **Reviewed** |
| Purchase and Supplier service audit | **Completed** |
| Entity and DbContext audit | **Completed** |
| Migration audit | **Completed** |
| Test database schema audit | **Completed** |
| Database repair | **Pending** |
| Validation and code improvements | **Pending** |
| Final API testing | **Pending** |

**Overall summary:** the main achievement of 28 December was the **detailed audit of the existing Purchase Management backend and of the database structure**. The audit found a **mismatch between the migration history and the actual schema** of `SalesManagementDB_Test`.

To keep the existing data safe, **no schema change or migration was executed**. The validation needed for the database repair must be completed before the next development step.