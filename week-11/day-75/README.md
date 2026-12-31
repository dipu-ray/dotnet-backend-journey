# Sales Management System
## Development Documentation: 31 December 2026

**Date:** 31 December 2026
**Current Phase:** Phase 06, Sales Management
**Today's Focus:** Sales Return, Customer Advance Wallet, Financial Transactions, and Sale Cancellation
**Status:** Entity and DTO Review, In Progress

## Table of Contents
- [1. Today's Work Summary](#1-todays-work-summary)
- [2. Files Reviewed](#2-files-reviewed)
- [3. Customer Advance Wallet](#3-customer-advance-wallet)
- [4. Sales Return Module](#4-sales-return-module)
- [5. Customer Financial Transactions](#5-customer-financial-transactions)
- [6. Customer Credit Transaction](#6-customer-credit-transaction)
- [7. Sale Advance Adjustment](#7-sale-advance-adjustment)
- [8. Sale Cancellation](#8-sale-cancellation)
- [9. Issues / Pending Review](#9-issues--pending-review)
- [10. Next Working Session and Progress](#10-next-working-session-and-progress)

---

## 1. Today's Work Summary

Today, the **financial transactions and the entity structure** of the Phase 06 Sales Management module were reviewed.

**Goals**
- Understand the accounting flow of the **Customer Advance Wallet**.
- Check the **refund and due adjustment** of Sale Return.
- Understand the difference between **Customer Credit** and **Financial Transactions**.
- Check the **financial settlement** of Sale Cancellation.
- Identify possible problems in the **entity relationships and business rules**.

> **Today's work was code review and business logic analysis only. No code or database was changed.**

---

## 2. Files Reviewed

| No. | File | Status |
|----:|------|--------|
| 1 | `Entities/CustomerAdvanceTransaction.cs` | Reviewed |
| 2 | `DTOs/CreateSaleReturnRequestDto.cs` | Reviewed |
| 3 | `Entities/SaleReturn.cs` | Reviewed |
| 4 | `Entities/CustomerFinancialTransaction.cs` | Reviewed |
| 5 | `Entities/SaleReturnDetail.cs` | Reviewed |
| 6 | `Entities/CustomerCreditTransaction.cs` | Reviewed |
| 7 | `Entities/SaleAdvanceAdjustment.cs` | Reviewed |
| 8 | `Entities/SaleCancellation.cs` | Reviewed |

---

## 3. Customer Advance Wallet

`CustomerAdvanceTransaction.cs` was reviewed and the **transaction type mapping** was verified.

| Type | Description | Effect |
|-----:|-------------|--------|
| 1 | Opening Balance Credit | Credit |
| 2 | Advance Received | Credit |
| 3 | Sale Advance Adjustment | Debit |
| 4 | Sale Return Credit | Credit |
| 5 | Sale Cancellation Advance Restore | Credit |
| 6 | Sale Cancellation Customer Credit | Credit |
| 7 | Manual Debit | Debit |
| 8 | Manual Credit | Credit |

**Findings**
- The **transaction amount is kept positive**, and the **type decides credit or debit**.
- There are **optional references** to the Sale, the Sale Return, and the Sale Cancellation.
- Every wallet transaction has a **`ReferenceNumber` and a `Description`** for auditing.
- The **numeric type mapping is used in several services**, so its **consistency** must be ensured in the future (for example with one shared enum).

---

## 4. Sales Return Module

**Reviewed:** `CreateSaleReturnRequestDto.cs`, `SaleReturn.cs`, `SaleReturnDetail.cs`

**Return conditions:** `1` = Normal, `2` = Damaged

**Return financial flow**
1. The customer's **outstanding due** is adjusted first.
2. Then the customer receives the **actual refund**.
3. The **remaining return amount** is credited to the **Customer Advance Wallet**.

**Important finding: PaymentMethod**

The DTO has **two properties**: `PaymentMethod` and `RefundPaymentMethod`.

- The method of the **actual refund** is set by **`RefundPaymentMethod`**, and it is stored in **`CustomerFinancialTransaction`**.
- Whether **`SaleReturn.PaymentMethod`** and the DTO's **`PaymentMethod`** are still needed **requires more verification**. **No property has been removed yet.**

**Other validation requirements**
- The return quantity cannot exceed the **remaining sold quantity** (after the previously returned quantity).
- The `SaleDetail` must **belong to the same Sale**.
- The **`ProductId` and the `SaleDetail`** relationship must be correct.
- The refund amount cannot exceed the **Return Amount**.
- If the refund amount is positive, **`RefundPaymentMethod` is required**.

---

## 5. Customer Financial Transactions

**Reviewed:** `Entities/CustomerFinancialTransaction.cs`

| Type | Description |
|-----:|-------------|
| 1 | Advance Received |
| 2 | Refund Paid |
| 3 | Manual Debit |
| 4 | Manual Credit |

**Finding:** the three transaction kinds have **different responsibilities**, and this **separation should be kept**.

| Transaction | Responsibility |
|-------------|----------------|
| **Customer Financial Transaction** | **Real money** movements (Cash, Bank, bKash, Nagad) |
| **Customer Advance Transaction** | The **customer wallet** credit and debit |
| **Customer Credit Transaction** | The adjustment of the customer's **outstanding due** (due ledger) |

---

## 6. Customer Credit Transaction

**Reviewed:** `Entities/CustomerCreditTransaction.cs`
**Types:** `1` = Credit, `2` = Debit. It manages the customer's **Due Ledger**.

**Review findings**
- **`SaleReturnId` is nullable.**
- A validation keeps the **transaction amount positive**.
- The transaction has a **reference to the Sale Return**.
- The **EF Core navigation property and relationship configuration** need more verification.

---

## 7. Sale Advance Adjustment

**Reviewed:** `Entities/SaleAdvanceAdjustment.cs`

It records the **use of a customer's wallet advance in a Sale**.

**Important relationships:** `SaleId`, `CustomerId`, `CustomerAdvanceTransactionId`

**Business rules**
- The **Adjustment Amount** and the **Wallet Debit Amount** must be **equal**.
- The **Customer ID must be consistent** across the sale and the wallet transaction.
- The advance amount **cannot exceed the Sale Net Amount**.
- When a sale is cancelled, the advance must be **restored only once**.

---

## 8. Sale Cancellation

**Reviewed:** `Entities/SaleCancellation.cs`

| Settlement type | Description |
|----------------:|-------------|
| 1 | Full Refund |
| 2 | Partial Refund + Cancellation Fee |
| 3 | Customer Credit |
| 4 | No External Payment / Zero Paid Cancellation |

**Financial records kept:** `ExternalPaidAmount`, `RefundAmount`, `CancellationFee`, `CustomerCreditAmount`, `RestoredAdvanceAmount`, `VoidedDueAmount`

**Findings**
- The structure supports a **financial audit** of the cancellation.
- There is **no explicit validation that blocks negative monetary values**.
- The **amount consistency for each settlement type** must be ensured in the **service layer**.
- The same amount must **not be refunded or credited more than once**.

---

## 9. Issues / Pending Review

| No. | Item | Status |
|----:|------|--------|
| 1 | SaleReturn `PaymentMethod` duplication | Pending Decision |
| 2 | Conditional `RefundPaymentMethod` validation | Verify |
| 3 | SaleCancellation monetary validation | Review Needed |
| 4 | `CustomerCreditTransaction` EF relationship | Verify |
| 5 | Wallet transaction type consistency | Verify |
| 6 | Sale Return financial calculation | Test Required |
| 7 | Cancellation settlement calculation | Test Required |
| 8 | Entity foreign keys and DeleteBehavior | Pending |

> **Important:** these are **review findings and pending verifications**. They must **not** be treated as **confirmed bugs**.

---

## 10. Next Working Session and Progress

**Starting point:** review `SalesManagement.DAL/Data/ApplicationDbContext.cs`

**What to check**
1. `DbSet` declarations
2. Entity relationships
3. Foreign key configuration
4. `DeleteBehavior`
5. Decimal precision
6. Unique and composite indexes
7. Nullable relationship configuration

After that, the related **services and tests** will be reviewed as needed.

**Phase 06 progress:** today's review covered the **entity and DTO level**. The **full database relationship review** and the **accounting validation** are still pending.

**Next goals**
- Finish the **entity relationship review**.
- Verify the **Sale Return** and **Sale Cancellation** accounting logic.
- Verify the consistency of the **wallet and the customer due**.
- Review the necessary **integration tests**.
- Make the needed **code changes after user approval**, based on the findings.

---

**Documentation Date:** 31 December 2026
**Project:** Sales Management System
**Development Status:** Phase 06, In Progress
**Today's Work:** Review and Analysis Only
**Code Changes:** None