# Daily Development Documentation: Purchase Management

**Project:** Sales Management System  
**Date:** 12 December 2026  
**Module:** Purchase Management  
**Technology:** C#, ASP.NET Core Web API, Entity Framework Core, SQL Server  
**Status:** Backend and API controller completed. API testing is pending.

> **About this document:** the work items, endpoints, business logic, build result, and pending tasks come from today's development notes. Sections marked **Illustrative** or **Proposed** add examples, code sketches, and suggestions to explain the logic. The real class names, property names, and values in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Today's Work Summary](#1-todays-work-summary)
- [2. Purchase Management Development](#2-purchase-management-development)
- [3. Business Logic Implemented](#3-business-logic-implemented)
- [4. API Reference](#4-api-reference)
- [5. Build and Verification](#5-build-and-verification)
- [6. Pending Tasks](#6-pending-tasks)
- [7. Testing Plan for the Pending Tasks](#7-testing-plan-for-the-pending-tasks)
- [8. Conclusion](#8-conclusion)

---

## 1. Today's Work Summary

The main goal of today's work was to **complete the Purchase Management backend** of the Sales Management System and to **create the API controller**.

| Area | Result |
|------|--------|
| Entities and enums | Created |
| Database configuration and migration | Completed |
| Repository and Unit of Work | Completed |
| DTOs | Created |
| Purchase service | Completed |
| Dependency Injection | Completed |
| Purchases API controller | Completed |
| Build | **Successful** |

---

## 2. Purchase Management Development

The following work was completed today.

### A. Purchase Entities and Enums

| # | Work item |
|---|-----------|
| 1 | **Purchase** entity created and configured |
| 2 | **PurchaseDetails** entity created |
| 3 | **PurchaseStatus** and **PurchasePaymentStatus** enums created |
| 4 | **PurchasePayment** entity created |
| 5 | **PurchasePaymentMethod** enum created |
| 6 | **SupplierCreditTransaction** entity created |
| 7 | **SupplierCreditTransactionType** enum created |

**How the entities relate (Illustrative)**

```
Supplier (1) ────< Purchase (1) ────< PurchaseDetails >──── (1) Product
                       │
                       └────< PurchasePayment

Supplier (1) ────< SupplierCreditTransaction   (the supplier ledger)
```

| Entity | Purpose | Typical properties (Illustrative) |
|--------|---------|-----------------------------------|
| **Purchase** | The purchase record (the header) | `Id`, `SupplierId`, `PurchaseDate`, `InvoiceNumber`, `TotalAmount`, `Discount`, `NetAmount`, `PaidAmount`, `PurchaseStatus`, `PaymentStatus` |
| **PurchaseDetails** | One product line of a purchase | `Id`, `PurchaseId`, `ProductId`, `Quantity`, `UnitPrice`, `TotalPrice` |
| **PurchasePayment** | A payment made to the supplier for a purchase | `Id`, `PurchaseId`, `PaymentMethod`, `Amount`, `PaymentDate` |
| **SupplierCreditTransaction** | One entry of the **supplier ledger** | `Id`, `SupplierId`, `PurchaseId`, `TransactionType`, `Amount`, `TransactionDate` |

**Enums (Illustrative values)**

| Enum | Purpose | Possible values |
|------|---------|-----------------|
| `PurchaseStatus` | The state of the purchase | for example Completed, Cancelled |
| `PurchasePaymentStatus` | How much of the purchase is paid | for example Unpaid, Partially Paid, Paid |
| `PurchasePaymentMethod` | How a payment was made | for example Cash |
| `SupplierCreditTransactionType` | The ledger entry type | Credit, Debit |

### B. Database Configuration

| # | Work item |
|---|-----------|
| 1 | **Purchase-related `DbSet`s** added to `ApplicationDbContext` |
| 2 | **Entity configuration** completed for **PurchasePayment** and **SupplierCreditTransaction** |
| 3 | **Foreign key relationships** and **delete behavior** defined |
| 4 | **Decimal precision** and property configuration completed |
| 5 | Migration **`AddPurchasePaymentAndSupplierCredit`** created |
| 6 | **Database update** completed |

**Entity configuration (Illustrative)**
```csharp
modelBuilder.Entity<PurchasePayment>(entity =>
{
    entity.Property(p => p.Amount).HasPrecision(18, 2);          // decimal precision

    entity.HasOne(p => p.Purchase)
          .WithMany(pu => pu.Payments)
          .HasForeignKey(p => p.PurchaseId)                      // foreign key
          .OnDelete(DeleteBehavior.Restrict);                    // delete behavior
});
```

| Setting | Why it matters |
|---------|----------------|
| **Decimal precision** | Money values keep the right number of digits and do not lose accuracy |
| **Foreign keys** | Link payments and ledger entries to their purchase and supplier |
| **Delete behavior** | Controls what happens to child records when a parent is deleted (for example, `Restrict` prevents deleting a purchase that has payments) |

**Migration commands (Illustrative)**
```powershell
Add-Migration AddPurchasePaymentAndSupplierCredit -Project SalesManagement.DAL -StartupProject SalesManagement.API
Update-Database -Project SalesManagement.DAL -StartupProject SalesManagement.API
```

### C. Repository and Unit of Work

| # | Work item |
|---|-----------|
| 1 | **`IPurchaseRepository`** created |
| 2 | **`PurchaseRepository`** created |
| 3 | The **Purchases repository** added to **`IUnitOfWork`** |
| 4 | The **`UnitOfWork`** implementation updated |

### D. Data Transfer Objects (DTOs)

| File | Purpose |
|------|---------|
| `PurchaseResponseDto.cs` | The purchase data returned by the API (list and details) |
| `PurchaseInvoiceResponseDto.cs` | The data of the **purchase invoice** |
| `CreatePurchaseRequest.cs` | The data needed to **create** a purchase |
| `UpdatePurchaseRequest.cs` | The data needed to **update** a purchase |

### E. Purchase Service

| # | Functionality |
|---|---------------|
| 1 | **`IPurchaseService`** interface created |
| 2 | **`PurchaseService`** implementation created |
| 3 | **Purchase list** and **details** retrieval |
| 4 | **Purchase invoice** retrieval |
| 5 | **Purchase creation with multiple products** |
| 6 | **Initial payment** handling |
| 7 | **Additional purchase payment** |
| 8 | **Purchase update** |
| 9 | **Purchase cancellation** |
| 10 | **Product stock update** and **latest purchase price update** |
| 11 | **Supplier credit and debit transaction** management |

### F. Dependency Injection

| # | Work item |
|---|-----------|
| 1 | `IPurchaseRepository` registration **confirmed** in `Program.cs` |
| 2 | `IPurchaseService` and `PurchaseService` registration **added** |
| 3 | The `UnitOfWork` dependency registration **kept** |

**Registration (Illustrative)**
```csharp
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### G. Purchases API Controller

`PurchasesController.cs` was created, and the following endpoints were implemented.

| HTTP method | Endpoint | Functionality |
|-------------|----------|---------------|
| **GET** | `/api/Purchases` | Get all purchases |
| **GET** | `/api/Purchases/{id}` | Get the purchase details |
| **GET** | `/api/Purchases/{id}/invoice` | Get the purchase invoice |
| **POST** | `/api/Purchases` | Create a new purchase |
| **PUT** | `/api/Purchases/{id}` | Update a purchase |
| **POST** | `/api/Purchases/{id}/payments` | Add a purchase payment |
| **PUT** | `/api/Purchases/{id}/cancel` | Cancel a purchase |

### Files by layer

| Layer | What was added or changed |
|-------|---------------------------|
| **Model** | Entities, enums, and the four DTOs |
| **DAL** | `ApplicationDbContext` (DbSets and configuration), the migration, `IPurchaseRepository`, `PurchaseRepository`, `IUnitOfWork`, and `UnitOfWork` |
| **BLL** | `IPurchaseService` and `PurchaseService` |
| **API** | `PurchasesController.cs` and the registrations in `Program.cs` |

---

## 3. Business Logic Implemented

| # | Rule |
|---|------|
| 1 | Creating a purchase **increases the product stock** |
| 2 | The product's **PurchasePrice is updated** to the **UnitPrice of the new purchase** |
| 3 | The purchase's **NetAmount is added to the Supplier Ledger as a Credit** |
| 4 | A **payment to the supplier adds a Debit** to the ledger |
| 5 | **Cancelling a purchase reverses the related stock** and **adjusts the Supplier Ledger** |
| 6 | The **supplier payable** is tracked through **PurchasePayment** and **SupplierCreditTransaction** records |

### The purchase flow

```
Create purchase (one or more products, optional initial payment)
        │
        ├── Product stock increases
        ├── Product PurchasePrice is updated (latest UnitPrice)
        ├── Supplier Ledger: Credit = NetAmount            (we now owe the supplier)
        └── Initial payment (if any): PurchasePayment + Supplier Ledger: Debit

Add payment later  ->  PurchasePayment + Supplier Ledger: Debit

Cancel purchase    ->  stock is reversed + Supplier Ledger is adjusted
```

### The supplier ledger

The supplier payable is **not one editable number**. It is **calculated from the ledger**, so every change has a record.

```
Supplier Payable = Sum of Credit entries - Sum of Debit entries
```

| Ledger entry | Effect on the payable |
|--------------|-----------------------|
| **Credit** (a purchase) | **Increases** what is owed to the supplier |
| **Debit** (a payment) | **Decreases** what is owed |

### Worked example (Illustrative)

**Purchase:** 20 units of Product A at 300, and 10 units of Product B at 150, with an initial payment of 4000.

| Line | Quantity | Unit price | Total |
|------|---------:|-----------:|------:|
| Product A | 20 | 300 | 6000 |
| Product B | 10 | 150 | 1500 |
| **Net amount** | | | **7500** |

| Step | Event | Stock A | Stock B | Ledger entry | Payable |
|------|-------|--------:|--------:|--------------|--------:|
| 0 | Before the purchase | 5 | 2 | | 0 |
| 1 | Purchase created | **25** (+20) | **12** (+10) | **Credit 7500** | 7500 |
| 2 | Initial payment 4000 | 25 | 12 | **Debit 4000** | 3500 |
| 3 | Additional payment 3500 | 25 | 12 | **Debit 3500** | 0 |

**Product purchase price:** after step 1, Product A's PurchasePrice becomes **300** and Product B's becomes **150** (the latest purchase prices).

**Cancellation (if the purchase were cancelled instead of step 3):** the stock is reversed (A: `25 - 20 = 5`, B: `12 - 10 = 2`) and the ledger is adjusted so that the **payable for this purchase is removed**. What remains of the paid amount depends on the cancellation rules of the module.

### Points to confirm during testing (Proposed)

| Point | Why it needs a check |
|-------|----------------------|
| **Cancelling after the stock was already sold** | Reversing the purchase stock could make the stock **negative**. Confirm what the system does |
| **Cancelling a purchase that has payments** | Confirm how the **paid amount** and the ledger are handled (for example, a refund entry) |
| **Latest purchase price** | The product's PurchasePrice shows the **last** purchase price, **not an average cost**. Profit reports should keep this in mind |
| **Updating a purchase** | Confirm that **stock and ledger** are corrected when quantities or prices change |

---

## 4. API Reference

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/Purchases` | List the purchases |
| GET | `/api/Purchases/{id}` | One purchase with its details |
| GET | `/api/Purchases/{id}/invoice` | The purchase invoice |
| POST | `/api/Purchases` | Create a purchase |
| PUT | `/api/Purchases/{id}` | Update a purchase |
| POST | `/api/Purchases/{id}/payments` | Add a payment to a purchase |
| PUT | `/api/Purchases/{id}/cancel` | Cancel a purchase |

### Example: create a purchase (Illustrative, adjust to the real DTO)

```http
POST /api/Purchases
```

```json
{
  "supplierId": 1,
  "purchaseDate": "2026-12-12T00:00:00",
  "discount": 0,
  "notes": "First purchase test",
  "items": [
    { "productId": 1, "quantity": 20, "unitPrice": 300 },
    { "productId": 2, "quantity": 10, "unitPrice": 150 }
  ],
  "payments": [
    { "paymentMethod": 1, "amount": 4000 }
  ]
}
```

| Part | Meaning |
|------|---------|
| `items` | The products, quantities, and the **purchase unit prices** (the supplier's price, so it comes from the request) |
| `payments` | An **optional initial payment**. Without it, the purchase is unpaid |

### Example: add a payment (Illustrative)

```http
POST /api/Purchases/1/payments
```

```json
{
  "paymentMethod": 1,
  "amount": 3500
}
```

### Example: cancel a purchase (Illustrative)

```http
PUT /api/Purchases/1/cancel
```

```json
{
  "reason": "Wrong order"
}
```

---

## 5. Build and Verification

At the end of today's development, **Build Solution** was run **several times** in Visual Studio.

**Final build result**

| Result | Count |
|--------|------:|
| **Succeeded** | 2 |
| **Failed** | 0 |
| **Up-to-date** | 3 |
| **Skipped** | 0 |

**Status: Build Successful**

---

## 6. Pending Tasks

| # | Task |
|---|------|
| 1 | **Purchase API testing** with Swagger |
| 2 | Test the **Create Purchase** API |
| 3 | Test the **purchase details** and **invoice** APIs |
| 4 | Test the **additional payment** API |
| 5 | Test **Purchase Update** and **Cancel** |
| 6 | **Verify the product stock** and the **Supplier Ledger balance** |
| 7 | Create a **Supplier Ledger API** if needed |
| 8 | Implement **Purchase Return Management** in the next phase |

---

## 7. Testing Plan for the Pending Tasks

### Suggested order of tests (Proposed)

| Step | Test | What to verify |
|------|------|----------------|
| 1 | **Create** a purchase **without payment** | The stock increases, the product purchase price is updated, the ledger shows a **Credit** equal to the net amount, and the payment status is **Unpaid** |
| 2 | **Create** a purchase **with an initial payment** | Besides step 1: a **PurchasePayment** and a **Debit** entry exist, and the status is **Partially Paid** (or **Paid**) |
| 3 | Get the **details** and the **invoice** | The data matches what was created |
| 4 | Add an **additional payment** | The paid amount and the status change, and a new **Debit** is added |
| 5 | Try an **overpayment** (more than the due) | Rejected |
| 6 | **Update** a purchase | The stock and the ledger are corrected |
| 7 | **Cancel** a purchase | The stock is reversed and the ledger is adjusted |
| 8 | **Verify** the final stock and the supplier balance | Both match the expected values |

### Verification queries (Illustrative, adjust the names)

```sql
-- Product stock and the latest purchase price
SELECT Id, Name, CurrentStock, PurchasePrice
FROM Products
WHERE Id IN (1, 2);
```

```sql
-- Supplier payable from the ledger
SELECT
    SUM(CASE WHEN TransactionType = 'Credit' THEN Amount ELSE 0 END)
  - SUM(CASE WHEN TransactionType = 'Debit'  THEN Amount ELSE 0 END) AS SupplierPayable
FROM SupplierCreditTransactions
WHERE SupplierId = 1;
```

```sql
-- A purchase's paid amount should equal the sum of its payments (no rows = consistent)
SELECT pu.Id, pu.PaidAmount, ISNULL(SUM(pp.Amount), 0) AS PaymentsTotal
FROM Purchases pu
LEFT JOIN PurchasePayments pp ON pp.PurchaseId = pu.Id
GROUP BY pu.Id, pu.PaidAmount
HAVING pu.PaidAmount <> ISNULL(SUM(pp.Amount), 0);
```

### Test case matrix (Proposed)

| Area | Test | Expected result |
|------|------|-----------------|
| Create | Purchase with **two or more products** | The stock of each product increases |
| Create | A **zero or negative** quantity or price | Rejected |
| Create | A purchase **without any product** | Rejected |
| Create | A **supplier that does not exist** | Rejected (`400` or `404`) |
| Payment | An **initial payment greater than the net amount** | Rejected |
| Payment | A payment **exactly equal to the due** | Accepted, and the status becomes **Paid** |
| Payment | A payment on an **already paid** purchase | Rejected |
| Update | Change a **quantity or a unit price** | The stock and the ledger are corrected |
| Cancel | Cancel an **unpaid** purchase | The stock is reversed, and the ledger is adjusted |
| Cancel | Cancel a purchase **whose stock was already sold** | Handled with a clear result (no negative stock) |
| Cancel | Cancel an **already cancelled** purchase | Rejected |
| Consistency | Compare the **ledger balance** with the **purchase due amounts** | They agree |

---

## 8. Conclusion

Today, the **backend implementation** and the **API controller development** of the **Purchase Management Module** were completed. The **repository**, **service**, **DTOs**, **Entity Framework Core configuration**, and **Dependency Injection** were integrated successfully.

The **final build was successful**. In the next session, the APIs will be tested through **Swagger**, and the **business logic** will be verified.