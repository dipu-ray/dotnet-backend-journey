# Sales Management System: Sales Module

**Development Documentation**
**Last updated:** 11 December 2026

> **About this document:** the features, business rules, endpoints, and test results come from the development notes. Sections marked **Illustrative** add code sketches, example data, and queries to explain the logic. The real class names, table names, and values in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Project Overview](#1-project-overview)
- [2. Sales Module Features](#2-sales-module-features)
- [3. Enums and Payment Status](#3-enums-and-payment-status)
- [4. Important Business Rules](#4-important-business-rules)
- [5. Customer Credit Ledger](#5-customer-credit-ledger)
- [6. Sales Returns](#6-sales-returns)
- [7. Sale Cancellation](#7-sale-cancellation)
- [8. API Reference](#8-api-reference)
- [9. Update Sale and Customer Change Protection](#9-update-sale-and-customer-change-protection)
- [10. Database and Transaction Handling](#10-database-and-transaction-handling)
- [11. Development and Testing Log (11 December 2026)](#11-development-and-testing-log-11-december-2026)
- [12. Next Development Tasks](#12-next-development-tasks)

---

## 1. Project Overview

The **Sales Management System** is a **multi-layer .NET application** for managing **products, customers, sales, payments, customer credit, returns, and stock movements**.

### Technology stack

| Item | Technology |
|------|------------|
| **Backend** | C#, ASP.NET Core Web API |
| **Framework** | .NET 10 |
| **ORM** | Entity Framework Core |
| **Database** | Microsoft SQL Server (LocalDB) |
| **Architecture** | Layered Architecture |

### Solution projects

| Project | Responsibility |
|---------|----------------|
| `SalesManagement.API` | API controllers and HTTP endpoints |
| `SalesManagement.BLL` | Business logic and the service layer |
| `SalesManagement.DAL` | Database context and repositories |
| `SalesManagement.Model` | Entities, DTOs, and enums |
| `SalesManagement.UI` | User interface |

### How the module is organized

```
Controller (API)   ->  receives the HTTP request and returns the response
Service (BLL)      ->  applies the business rules, and runs the transactions
Repository / DbContext (DAL)  ->  reads and writes the database
```

---

## 2. Sales Module Features

### 2.1 Sale Management

| Feature | Details |
|---------|---------|
| **Create** | Create sales with **one or more product items** |
| **Retrieve** | Get **all sales** and the **details of one sale** |
| **Totals** | **Calculate the sale totals** automatically, using the **product selling prices** |
| **Discount** | **Apply discounts** and calculate the **net amount** |
| **Update** | **Update completed sales** |
| **Cancel** | **Cancel eligible sales without physically deleting** the records |

### 2.2 Payment Management

A sale can be created **with or without payment**.

| Payment feature | Description |
|-----------------|-------------|
| **Unpaid sales** | A sale with no payment |
| **Partial payments** | Part of the amount is paid |
| **Full payments** | The whole amount is paid |
| **Split payments** | One sale paid with **Cash and Customer Credit** together |
| **Additional payments** | More payments **against an existing sale** |
| **Payment history** | **Each payment is stored individually** for the sale |

### 2.3 Customer Credit Management

| Feature | Details |
|---------|---------|
| **Balance** | The customer credit balance is **calculated from the credit and debit ledger transactions** |
| **Sufficient credit** | A **Customer Credit payment needs enough available credit** |
| **Ledger entry** | A successful Customer Credit payment **creates a debit transaction** |
| **Check** | The credit balance can be **checked through the API** |

### 2.4 Sales Returns

| Feature | Details |
|---------|---------|
| **Partial and full returns** | Supported |
| **Original quantities** | The **original sale item quantities are preserved** |
| **Limit** | A customer **cannot return more than the remaining returnable quantity** |
| **Amount** | The **return amount** uses the **original sale item prices** |
| **Condition** | **Good**, or **Damaged / Defective / Expired** |
| **Stock** | **Good** products are **added back to stock**. **Damaged or unusable** products are **not** |
| **Return method** | **Cash Refund** or **Customer Credit** |
| **Records** | The **return reasons** and the **return records** are stored |

### 2.5 Sale Cancellation

| Feature | Details |
|---------|---------|
| **Soft cancel** | A cancelled sale is **kept in the database** |
| **Stock** | The **stock is restored** when an **eligible** sale is cancelled |
| **Audit data** | The **cancellation reason** and the **cancellation timestamp** are stored |
| **Restriction** | A sale with **payment history or returns cannot be cancelled** under the current business rules |

### Sale lifecycle

```
Sale created (Completed)
   │
   ├── Payments added  ->  Unpaid / Partially Paid / Paid
   │
   ├── Updated (while Completed, and within the rules)
   │
   ├── Returned (partial or full)  ->  stock and refund / credit handled
   │
   └── Cancelled (only if no payment history and no returns)  ->  stock restored
```

---

## 3. Enums and Payment Status

### Payment methods

| Method | Enum value |
|--------|-----------:|
| **Cash** | `1` |
| **Customer Credit** | `2` |

### Payment status

| Status | Enum value | Meaning |
|--------|-----------:|---------|
| **Unpaid** | `1` | Nothing has been paid |
| **Partially Paid** | `2` | Something is paid, and an amount is still due |
| **Paid** | `3` | The full net amount is paid |

### Enums (Illustrative)

```csharp
public enum PaymentMethod
{
    Cash = 1,
    CustomerCredit = 2
}

public enum PaymentStatus
{
    Unpaid = 1,
    PartiallyPaid = 2,
    Paid = 3
}
```

### How the payment status follows the amounts

```
Due Amount = Net Amount - Paid Amount
```

| Paid Amount | Due Amount | Payment Status |
|-------------|------------|----------------|
| `0` | Equal to the net amount | **Unpaid** |
| Between `0` and the net amount | Greater than `0` | **Partially Paid** |
| Equal to the net amount | `0` | **Paid** |

**Example (Illustrative)**

| Step | Action | Paid | Due | Status |
|------|--------|-----:|----:|--------|
| 1 | Sale created, net amount **500**, no payment | 0 | 500 | Unpaid |
| 2 | Cash payment **300** | 300 | 200 | Partially Paid |
| 3 | Customer Credit payment **40** | 340 | 160 | Partially Paid |
| 4 | Cash payment **160** | 500 | 0 | Paid |

---

## 4. Important Business Rules

| # | Rule | Why it matters |
|---|------|----------------|
| 1 | A sale **must contain at least one product** | A sale without items has no meaning |
| 2 | Sale quantities **must be valid and available in stock** | Prevents selling stock that does not exist |
| 3 | The **selling prices are retrieved from the database** during sale creation | The client cannot set or change the price |
| 4 | The **discount cannot be negative** | A negative discount would raise the price |
| 5 | The **payment amount must be greater than zero** | Zero or negative payments are not valid |
| 6 | A payment **cannot exceed the outstanding due amount** | Prevents overpayment |
| 7 | A **Customer Credit payment needs sufficient available credit** | A customer cannot spend credit they do not have |
| 8 | **Sale payment and the related credit-ledger updates run in one database transaction** | Both succeed together, or none is saved |
| 9 | The **net amount cannot be reduced below the amount already paid** | The customer would otherwise have paid more than the sale |
| 10 | The **customer cannot be changed** after payment history exists, or when the paid amount is greater than zero | The payments and credit entries belong to that customer |
| 11 | **Only completed sales** can be updated or cancelled (subject to the other validation rules) | A cancelled sale cannot be changed again |

**Example of rule 9 (Illustrative):** a sale has a net amount of **500** and **340** is already paid. Applying a discount that brings the net amount to **300** is **rejected**, because 300 is less than the 340 already paid.

**Example of rule 6 (Illustrative):** the due amount is **160**. A payment of **200** is **rejected**, and a payment of **160** is accepted.

---

## 5. Customer Credit Ledger

The customer's credit is **not stored as one editable number**. It is **calculated from a ledger** of credit and debit transactions, so every change has a record.

```
Credit Balance = Sum of credit transactions - Sum of debit transactions
```

| Transaction | Effect on the balance |
|-------------|-----------------------|
| **Credit** (for example an advance, or a return given as credit) | **Increases** |
| **Debit** (for example a payment made with Customer Credit) | **Decreases** |

**Example ledger (Illustrative)**

| # | Transaction | Type | Amount | Balance |
|---|-------------|------|-------:|--------:|
| 1 | Customer credit added | Credit | 500 | 500 |
| 2 | Payment of sale **17** with Customer Credit | **Debit** | 40 | **460** |

**Customer Credit payment, step by step**

```
1. Read the customer's credit balance from the ledger
        ↓
2. Is the balance at least the payment amount?
        ├── No  ->  reject (insufficient customer credit)
        └── Yes ->  continue
        ↓
3. In one transaction: save the payment AND create the debit transaction
        ↓
4. The balance is reduced; the sale's paid amount and due amount are updated
```

**Query to check a balance (Illustrative, adjust the names)**
```sql
SELECT
    SUM(CASE WHEN TransactionType = 'Credit' THEN Amount ELSE 0 END)
  - SUM(CASE WHEN TransactionType = 'Debit'  THEN Amount ELSE 0 END) AS CreditBalance
FROM CustomerCreditTransactions
WHERE CustomerId = 3;
```

---

## 6. Sales Returns

### Rules

| Rule | Details |
|------|---------|
| **Partial or full** | A customer can return part of a sale, or all of it |
| **Original quantities preserved** | The original sale item quantities are **never changed** |
| **Returnable quantity** | `Remaining Returnable = Sold Quantity - Already Returned Quantity` |
| **Return amount** | `Return Quantity × Original Sale Item Price` |
| **Linked** | The return belongs to the **original sale** |

**Example (Illustrative)**

| Item | Sold | Already returned | Remaining returnable | Customer returns | Result |
|------|-----:|-----------------:|---------------------:|-----------------:|--------|
| Product A | 5 | 2 | 3 | 3 | Accepted |
| Product A | 5 | 2 | 3 | 4 | **Rejected** (more than the remaining 3) |

### Return condition and stock

| Condition | Stock effect |
|-----------|--------------|
| **Good** | The returned quantity is **added back to stock** |
| **Damaged / Defective / Expired** | **Not** added back to stock (the product cannot be resold) |

### Return method

| Method | What the customer receives |
|--------|----------------------------|
| **Cash Refund** | The return amount is **refunded in cash** |
| **Customer Credit** | The return amount is given to the customer **as credit** |

### Stored data

The **return reason** and the **return record** (with its items) are stored, so every return can be traced.

---

## 7. Sale Cancellation

### Rules

| Rule | Details |
|------|---------|
| **No physical delete** | The cancelled sale is **kept**, and marked as cancelled |
| **Stock restored** | The sold quantities are **added back** to the stock |
| **Reason and time** | The **cancellation reason** and **timestamp** are stored |
| **Not allowed** | A sale with **payment history** or **returns** |
| **Status** | Only a **completed** sale can be cancelled |

### Decision flow

```
Cancel request for a sale
        │
        ▼
Is the sale Completed?  ── No ──►  Reject
        │ Yes
        ▼
Has it any payment history?  ── Yes ──►  Reject
        │ No
        ▼
Has it any returns?  ── Yes ──►  Reject
        │ No
        ▼
Mark as cancelled + store reason and timestamp + restore stock (in a transaction)
```

**Why keep the record?** The sales history, the audit trail, and the reports stay complete. Only the **stock** and the **status** change.

---

## 8. API Reference

| Item | Value |
|------|-------|
| **Base URL** | `https://localhost:7212/api` |
| **Swagger** | `https://localhost:7212/swagger` |
| **HTTP test file** | `SalesManagement.API/Sales.http` (used in Visual Studio) |

### Important endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/Sales` | Retrieve **all sales** |
| `GET` | `/Sales/{id}` | Retrieve **sale details and payment history** |
| `POST` | `/Sales` | **Create** a new sale |
| `PUT` | `/Sales/{id}` | **Update** a sale |
| `POST` | `/Sales/{id}/payments` | **Add a payment** to an existing sale |
| `PUT` | `/Sales/{id}/cancel` | **Cancel** an eligible sale |
| `GET` | `/Customers/{id}/credit-balance` | Retrieve a **customer's credit balance** |

### 8.1 Create Sale API

```http
POST /api/Sales
```

The Create Sale API supports sales **with or without payment**. The payment information is supplied through the **`payments`** array.

**Example request (Illustrative, adjust to the real DTO)**
```json
{
  "customerId": 3,
  "discount": 0,
  "notes": "Sale with split payment",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 2, "quantity": 1 }
  ],
  "payments": [
    { "paymentMethod": 1, "amount": 300 },
    { "paymentMethod": 2, "amount": 40 }
  ]
}
```

| Part | Meaning |
|------|---------|
| `items` | The products and quantities. **Prices are not sent**: the server reads them from the database |
| `payments` | **Zero or more** payments. An empty or missing array creates an **unpaid** sale |
| `paymentMethod` | `1` Cash, `2` Customer Credit |

### 8.2 Add Payment API

```http
POST /api/Sales/{id}/payments
```

**Cash payment**
```json
{
  "paymentMethod": 1,
  "amount": 100
}
```

**Customer Credit payment**
```json
{
  "paymentMethod": 2,
  "amount": 100
}
```

The system **validates the payment amount, the outstanding due, and the available customer credit** before accepting a payment.

| Situation | Result |
|-----------|--------|
| Valid payment | Accepted, and the payment history grows |
| Amount is zero or negative | **Rejected** |
| Amount is more than the due | **Rejected** (overpayment) |
| Customer Credit without enough credit | **Rejected** (insufficient customer credit) |

### 8.3 Update Sale API

```http
PUT /api/Sales/{id}
```

**Request body**
```json
{
  "invoiceNumber": "INV-PAY-TEST-001",
  "customerId": 8,
  "saleDate": "2026-12-11T00:00:00",
  "discount": 0,
  "notes": "Sale update test"
}
```

See the next section for the customer change protection.

### 8.4 Using `Sales.http` in Visual Studio (Illustrative)

```http
@baseUrl = https://localhost:7212/api

### Get all sales
GET {{baseUrl}}/Sales

### Get one sale with its payment history
GET {{baseUrl}}/Sales/17

### Add a cash payment
POST {{baseUrl}}/Sales/17/payments
Content-Type: application/json

{
  "paymentMethod": 1,
  "amount": 100
}

### Get a customer's credit balance
GET {{baseUrl}}/Customers/3/credit-balance
```

Each request can be **sent directly** from the editor, and the response is shown beside it.

---

## 9. Update Sale and Customer Change Protection

### The rule

**The customer of a sale cannot be changed when payment history already exists.** The payments (and any credit ledger entries) belong to that customer, so changing the customer would attach the money to the wrong person.

**Expected response: HTTP 400 Bad Request**
```json
{
  "message": "Customer cannot be changed because this sale has payment history."
}
```

### The EF Core tracking issue and the fix

| | Details |
|---|---------|
| **Problem** | During the first test, the customer **was changed** even though the sale had payments |
| **Cause** | **EF Core change tracking.** A tracked entity that had already been modified **hid the original `CustomerId`**, so the validation compared the new value with itself |
| **Fix** | The service **reads the original sale with `AsNoTracking()`** before applying the updates |

**How it went wrong (Illustrative)**

```
1. Load the sale (tracked)                     CustomerId = 3
2. Apply the request to the tracked entity     CustomerId = 8   (now changed in memory)
3. Validate: "was the customer changed?"       compares 8 with 8  ->  looks unchanged
4. Save                                         the customer is changed in the database
```

**The fix (Illustrative)**

```csharp
public async Task<Sale> UpdateSaleAsync(int id, UpdateSaleRequest request)
{
    // Read the ORIGINAL values without tracking, so later changes cannot affect them
    var original = await _context.Sales
        .AsNoTracking()
        .Include(s => s.Payments)
        .FirstOrDefaultAsync(s => s.Id == id)
        ?? throw new KeyNotFoundException("Sale not found.");

    bool hasPayments = original.Payments.Any() || original.PaidAmount > 0;

    if (original.CustomerId != request.CustomerId && hasPayments)
    {
        throw new InvalidOperationException(
            "Customer cannot be changed because this sale has payment history.");
    }

    // ...load the tracked entity and apply the allowed updates
}
```

```
1. Read the original sale WITHOUT tracking      CustomerId = 3   (a safe snapshot)
2. Validate against the snapshot                3 <> 8 and payment history exists  ->  reject (HTTP 400)
3. Only if valid: load the tracked entity and apply the update
```

**Lesson:** when a validation depends on the **original values**, read them **without tracking**, so they cannot be changed by the update itself.

### Rules that apply when updating a sale

| Rule | Details |
|------|---------|
| Only a **completed** sale can be updated | A cancelled sale cannot be changed |
| The **net amount cannot go below the paid amount** | Protects against an overpaid sale |
| The **customer cannot change** when there is payment history or a paid amount | Protects the payment ownership |

---

## 10. Database and Transaction Handling

| Principle | Details |
|-----------|---------|
| **ORM** | **Entity Framework Core** is used for the database operations |
| **Transactions** | **Sale creation, payments, stock changes, and credit-ledger updates** use database transactions where required |
| **Returns** | **Return operations** use transaction-based processing |
| **Payment history** | Stored **separately** from the Sale record |
| **Credit movements** | Recorded in the **customer credit transaction ledger** |
| **Consistency** | Transactions keep the data consistent when **several related records** change together |

### What each operation changes together

| Operation | Records changed in one transaction |
|-----------|------------------------------------|
| **Create sale** | Sale, sale items, **stock**, and any payments with their **credit ledger entries** |
| **Add payment** | Payment record, the sale's paid and due amounts, and a **debit** entry for a Customer Credit payment |
| **Return** | Return record and items, **stock** (for good items), and the **refund or credit** |
| **Cancel sale** | Sale status, reason, timestamp, and the **stock restoration** |

### Consistency checks (Illustrative, adjust the names)

```sql
-- The sale's paid amount should equal the sum of its payments
SELECT s.Id, s.PaidAmount, ISNULL(SUM(p.Amount), 0) AS PaymentsTotal
FROM Sales s
LEFT JOIN SalePayments p ON p.SaleId = s.Id
GROUP BY s.Id, s.PaidAmount
HAVING s.PaidAmount <> ISNULL(SUM(p.Amount), 0);     -- no rows = consistent
```

```sql
-- Payment history of one sale
SELECT PaymentMethod, Amount, PaymentDate
FROM SalePayments
WHERE SaleId = 17
ORDER BY PaymentDate;
```

---

## 11. Development and Testing Log (11 December 2026)

### Completed work

| # | Work item | Status |
|---|-----------|--------|
| 1 | Implemented and tested **sale creation without payment** | Done |
| 2 | Tested **Cash payment** | Done |
| 3 | Tested **Customer Credit payment** | Done |
| 4 | Tested **split payment** | Done |
| 5 | Tested **partial payments on existing sales** | Done |
| 6 | Verified **overpayment rejection** | Done |
| 7 | Verified **insufficient customer credit validation** | Done |
| 8 | Added `UpdateSaleRequest.cs` | Done |
| 9 | Added the `PUT /api/Sales/{id}` endpoint to `SalesController` | Done |
| 10 | Added **customer-change validation** in `SaleService` | Done |
| 11 | Fixed the **EF Core tracking issue** using `AsNoTracking()` | Done |
| 12 | Successfully tested the **customer-change protection** | Done |
| 13 | The latest **solution build completed with zero errors** | Done |

### Payment testing summary

| Test scenario | Result |
|---------------|--------|
| Create sale without payment | **Successful** |
| Create sale with Cash payment | **Successful** |
| Create sale with Customer Credit | **Successful** |
| Create sale with split payment | **Successful** |
| Add partial Cash payment | **Successful** |
| Add partial Customer Credit payment | **Successful** |
| Attempt overpayment | **Rejected** |
| Insufficient Customer Credit | **Rejected** |

### Customer change validation test

**Tested sale**

| Field | Value |
|-------|------:|
| Sale ID | `17` |
| Invoice Number | `INV-PAY-TEST-001` |
| Original Customer ID | `3` |
| Paid Amount | `340.00` |
| Payment Records | `2` |

**Payment history**

| Payment method | Amount |
|----------------|-------:|
| Cash | `300.00` |
| Customer Credit | `40.00` |
| **Total paid** | **`340.00`** |

**What happened**

| Step | Event |
|------|-------|
| 1 | In the **first test**, the customer was **unexpectedly changed** because of the EF Core tracking issue |
| 2 | The **test record was restored** to Customer ID `3` **directly in SQL Server** |
| 3 | The **`AsNoTracking()` fix** was applied |
| 4 | An update request tried to change the Customer ID **from `3` to `8`** |
| 5 | It was **rejected with the expected HTTP 400** response |

**Final result:** the **customer change protection is working correctly**.

> Direct database edits should be used **only for test data**, as it was done here.

---

## 12. Next Development Tasks

### Planned

| # | Task |
|---|------|
| 1 | Test **customer changes on a sale without payment history** |
| 2 | **Verify other Sale Update scenarios** |
| 3 | **Continue improving and testing** the Sales module |

### Suggested test cases (Proposed)

| Area | Test | Expected result |
|------|------|-----------------|
| **Update** | Change the customer on a sale **without payment history** | **Accepted** |
| **Update** | Change only the **notes** or the **sale date** on a sale **with** payments | Accepted |
| **Update** | A discount that makes the **net amount lower than the paid amount** | **Rejected** (rule 9) |
| **Update** | Update a **cancelled** sale | **Rejected** (rule 11) |
| **Update** | Update a sale that **does not exist** | `404 Not Found` |
| **Update** | A **negative discount** | **Rejected** (rule 4) |
| **Payment** | Payment of **zero** or a **negative** amount | **Rejected** (rule 5) |
| **Payment** | A payment **exactly equal to the due** | Accepted, and the status becomes **Paid** |
| **Payment** | A payment on an **already Paid** sale | **Rejected** (nothing is due) |
| **Cancellation** | Cancel an **unpaid** sale | Accepted, and the **stock is restored** |
| **Cancellation** | Cancel a sale **with payment history** | **Rejected** |
| **Cancellation** | Cancel a sale **with a return** | **Rejected** |
| **Return** | Return the **full remaining quantity** | Accepted |
| **Return** | Return **more than the remaining** quantity | **Rejected** |
| **Return** | Return a **damaged** product | Accepted, and the **stock is not increased** |
| **Return** | Return a **good** product | Accepted, and the **stock is increased** |
| **Consistency** | Run the **paid amount vs payments total** query after the tests | No inconsistent rows |

---

**Documentation status:** updated through **11 December 2026**.