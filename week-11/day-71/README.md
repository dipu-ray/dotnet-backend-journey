# Phase 04: Customer & Supplier Management: Daily Progress Report

**Date:** 27 December 2026
**Project:** Sales Management System
**Status:** In Progress

> **About this document:** the work, the transaction types, the decisions, the rules, the DTO, the build result, and the next steps come from today's progress notes. Sections marked **Illustrative** or **Proposed** add explanations, worked examples, and code sketches. The real code and the exact definitions in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Today's Work](#1-todays-work)
- [2. Customer Ledger Review](#2-customer-ledger-review)
- [3. Sale Payment Audit](#3-sale-payment-audit)
- [4. Sale Return: Approved Business Rules](#4-sale-return-approved-business-rules)
- [5. Refund Payment Method Decision](#5-refund-payment-method-decision)
- [6. DTO Updated](#6-dto-updated)
- [7. Build Verification](#7-build-verification)
- [8. Files Status](#8-files-status)
- [9. Next Working Session](#9-next-working-session)
- [10. Final Status](#10-final-status)

---

## 1. Today's Work

Today, the **Customer Ledger** and the **financial accounting of Sale Return** were reviewed.

**Completed work**

| # | Work item |
|---|-----------|
| 1 | **`CustomerService.cs`** review |
| 2 | **Customer Ledger logic** audit |
| 3 | **Sale Payment accounting** audit |
| 4 | **Sale Return business rules** defined |
| 5 | **Refund Payment Method** design |
| 6 | **`CreateSaleReturnRequestDto.cs`** updated |
| 7 | **Full Solution Build** |

---

## 2. Customer Ledger Review

**File:** `SalesManagement.BLL/Services/CustomerService.cs`

### Current ledger transaction types

| Transaction | Effect |
|-------------|--------|
| **Sale** | **Debit** |
| **Payment** | **Credit** |
| **Sale Return** | **Credit** |
| **Advance Received** | **Credit** |
| **Refund Paid** | **Debit** |
| **Manual Debit** | **Debit** |
| **Manual Credit** | **Credit** |

### Balance formula

```
Running Balance = Previous Balance + Debit - Credit
```

| Balance | Meaning |
|---------|---------|
| **Positive** | The **customer owes the business** (a **due**) |
| **Zero** | Settled |
| **Negative** | The **business owes the customer** (a customer **advance**) |

**Why these effects?** A **sale** increases what the customer owes (**debit**). A **payment**, a **return**, or an **advance** reduces what the customer owes (**credit**). A **refund paid** gives money back to the customer, so it moves the balance **back up** (**debit**).

### Important decision

> **The full amount of a Sale Return is credited in the ledger once.**
> **The due adjustment is not credited separately.** This avoids **double counting**.

**Why:** the **due adjustment** is only a **part** of the same return credit. It shows **how much of the credit cleared the customer's due**. The ledger balance already reflects it.

```
Without the rule (wrong):   Credit 1000 (return) + Credit 400 (due adjustment) = 1400  ->  too much credit
With the rule (correct):    Credit 1000 (return)                               = 1000
```

**`CustomerService.cs`:** the existing ledger logic will **not be changed** for now.

### Worked example: a ledger (Illustrative)

A sale of 1,000, a payment of 600, then a return of 1,000, and a refund of 300.

| # | Transaction | Debit | Credit | Running balance | Meaning |
|---|-------------|------:|-------:|----------------:|---------|
| 0 | Opening | | | 0 | |
| 1 | **Sale** | 1,000 | | **1,000** | Customer owes 1,000 |
| 2 | **Payment** | | 600 | **400** | Customer owes 400 |
| 3 | **Sale Return** | | 1,000 | **−600** | The business owes the customer 600 (**advance**) |
| 4 | **Refund Paid** | 300 | | **−300** | **Advance of 300** remains |

**Step 3 in detail:** before the return, the customer owed **400**. The **1,000 credit** first **clears the 400 due** (balance 0), and the **remaining 600** becomes an **advance** (balance −600). There is **no separate due-adjustment entry**.

---

## 3. Sale Payment Audit

**File:** `SalesManagement.Model/DTOs/CreateSalePaymentRequestDto.cs`

### Payment methods

| # | Method |
|---|--------|
| 1 | **Cash** |
| 2 | **Bank** |
| 3 | **bKash** |
| 4 | **Nagad** |

### Database audit

| Check | Finding |
|-------|---------|
| **`PaidAmount` and payment history mismatch** | **None found** |
| **Invalid `PaymentDate`** | **None found** |
| **Orphan payment** (a payment without a sale) | **None found** |
| **Duplicate payment candidate** | **None found** |
| **Invalid `PaidAmount`** | **None found** |

**Result:** the **audited Sale Payment records are correct.**

### The audit queries (Illustrative, adjust the names)

```sql
-- 1. PaidAmount must equal the sum of the payments (no rows = consistent)
SELECT s.Id, s.PaidAmount, ISNULL(SUM(p.Amount), 0) AS PaymentsTotal
FROM Sales s
LEFT JOIN SalePayments p ON p.SaleId = s.Id
GROUP BY s.Id, s.PaidAmount
HAVING s.PaidAmount <> ISNULL(SUM(p.Amount), 0);

-- 2. Invalid payment dates (in the future, or before the sale)
SELECT p.Id, p.PaymentDate, s.SaleDate
FROM SalePayments p
JOIN Sales s ON s.Id = p.SaleId
WHERE p.PaymentDate > GETDATE() OR p.PaymentDate < s.SaleDate;

-- 3. Orphan payments
SELECT p.Id FROM SalePayments p
LEFT JOIN Sales s ON s.Id = p.SaleId
WHERE s.Id IS NULL;

-- 4. Duplicate payment candidates (the same sale, amount, date, and method)
SELECT SaleId, Amount, PaymentDate, PaymentMethod, COUNT(*) AS Times
FROM SalePayments
GROUP BY SaleId, Amount, PaymentDate, PaymentMethod
HAVING COUNT(*) > 1;

-- 5. Invalid PaidAmount (negative, or above the net amount)
SELECT Id, PaidAmount, NetAmount FROM Sales
WHERE PaidAmount < 0 OR PaidAmount > NetAmount;
```

---

## 4. Sale Return: Approved Business Rules

It was decided to **improve the financial accounting of Sale Return**.

### Rules

| # | Rule |
|---|------|
| 1 | **First, the customer's outstanding due is adjusted** |
| 2 | **Any extra return amount stays as a Customer Advance** |
| 3 | If a **refund is actually paid**, **only that amount** is recorded as **Refund Paid** |
| 4 | If **no refund** is paid, **no Refund Paid transaction** is created |
| 5 | The **refund amount cannot exceed the Maximum Refundable Amount** |

### The calculation (Illustrative definitions)

```
Due Adjustment     = the smaller of (Return Amount, Outstanding Due)
Excess Amount      = Return Amount - Due Adjustment
Maximum Refundable = Excess Amount            (the part not used to clear the due)
Customer Advance   = Excess Amount - Refund Paid Amount
```

> The **Maximum Refundable Amount** is shown here as the **excess after the due adjustment**. Confirm the exact definition in the project (for example, whether it is also limited by the amount actually paid).

### The approved example

| Description | Amount |
|-------------|-------:|
| **Return Amount** | ৳1,000 |
| **Outstanding Due** | ৳400 |
| **Due Adjustment** | ৳400 |
| **Actual Refund** | ৳300 |
| **Customer Advance** | ৳300 |

```
Return 1,000  ->  Due Adjustment 400  ->  Excess 600  ->  Refund 300  ->  Customer Advance 300
```

### More cases (Illustrative)

| Case | Return | Outstanding due | Refund paid | Due adjustment | Excess (max refundable) | Customer advance | Result |
|------|-------:|----------------:|------------:|---------------:|------------------------:|-----------------:|--------|
| **A** (approved example) | 1,000 | 400 | 300 | 400 | 600 | **300** | Accepted |
| **B** (no refund) | 1,000 | 400 | 0 | 400 | 600 | **600** | Accepted, **no Refund Paid transaction** |
| **C** (full refund of the excess) | 1,000 | 400 | 600 | 400 | 600 | **0** | Accepted |
| **D** (refund too high) | 1,000 | 400 | 700 | 400 | 600 | | **Rejected** (700 is more than 600) |
| **E** (return smaller than the due) | 300 | 400 | 0 | 300 | 0 | 0 | Accepted. **Due left: 100.** No refund is possible |
| **F** (no due) | 500 | 0 | 200 | 0 | 500 | **300** | Accepted |

### The ledger entries for the approved example

| Transaction | Debit | Credit | Written? |
|-------------|------:|-------:|----------|
| **Sale Return** | | 1,000 | **Yes, once, for the full return amount** |
| Due Adjustment | | | **No separate entry** (it is part of the return credit) |
| **Refund Paid** | 300 | | **Yes, only because a refund was paid** |

---

## 5. Refund Payment Method Decision

**Final decision:** the **Return `PaymentMethod`** and the **`RefundPaymentMethod`** are **kept separate**.

**Why:** **accepting the return** and **paying the actual refund** are **two different business events**. They can happen **in different ways**, and the money moves **at different times**.

### Example

| Field | Value |
|-------|-------|
| Return `PaymentMethod` | **Cash** |
| `RefundPaymentMethod` | **bKash** |

### Why it matters

| Benefit | Explanation |
|---------|-------------|
| **Correct financial records** | A refund paid by **bKash** reduces the **bKash** balance, **not** the cash balance |
| **Accurate balances** | **Cash, Bank, bKash, and Nagad** each keep a correct record |
| **Clear history** | The return and the refund are **two separate records**, each with its own method |

| Event | Field | Meaning |
|-------|-------|---------|
| **The return** | `PaymentMethod` | Belongs to the **return event** |
| **The refund** | `RefundPaymentMethod` | Belongs to the **refund event** (how the money was actually paid back) |

---

## 6. DTO Updated

**File:** `SalesManagement.Model/DTOs/CreateSaleReturnRequestDto.cs`

### New properties

| Property | Purpose |
|----------|---------|
| **`RefundPaidAmount`** | The amount of the **actual refund** |
| **`RefundPaymentMethod`** | The **method** used to pay the refund |

### Current DTO properties

| Property | Purpose |
|----------|---------|
| `SaleId` | The sale being returned |
| `ReturnDate` | The date of the return |
| `PaymentMethod` | The payment method of the return |
| **`RefundPaidAmount`** | The actual refund (**new**) |
| **`RefundPaymentMethod`** | The refund's method (**new**) |
| `ReturnReason` | The reason for the return |
| `Notes` | Optional notes |
| `Items` | The returned items |

### Validation rules

| # | Rule |
|---|------|
| 1 | **`RefundPaidAmount` minimum is 0** |
| 2 | If **`RefundPaidAmount` is greater than 0**, **`RefundPaymentMethod` is required** |
| 3 | If **`RefundPaidAmount` is 0**, **`RefundPaymentMethod` is not required** |
| 4 | The refund amount **cannot exceed the Maximum Refundable Amount** |

### DTO sketch (Illustrative)

```csharp
public class CreateSaleReturnRequestDto : IValidatableObject
{
    [Required]
    public int SaleId { get; set; }

    public DateTime ReturnDate { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    [Range(0, double.MaxValue)]                          // rule 1: minimum 0
    public decimal RefundPaidAmount { get; set; }

    public PaymentMethod? RefundPaymentMethod { get; set; }

    [Required]
    public string ReturnReason { get; set; } = string.Empty;

    public string? Notes { get; set; }

    [Required, MinLength(1)]
    public List<CreateSaleReturnItemDto> Items { get; set; } = new();

    // rules 2 and 3: a conditional rule
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (RefundPaidAmount > 0 && RefundPaymentMethod == null)
        {
            yield return new ValidationResult(
                "Refund payment method is required when a refund amount is given.",
                new[] { nameof(RefundPaymentMethod) });
        }
    }
}
```

### Where each rule is checked

| Rule | Where | Why |
|------|-------|-----|
| Minimum 0 | **DTO** | Needs only the request |
| Refund method required when the amount is above 0 | **DTO** | Needs only the request |
| **Refund cannot exceed the Maximum Refundable Amount** | **Service** | It needs the **sale, the due, and the returned items** from the database |

> **Note:** the **DTO update is complete. The service-level validation is still pending.**

---

## 7. Build Verification

| Item | Result |
|------|--------|
| **Visual Studio Full Solution Build** | **5 succeeded, 0 failed** |
| **Status** | **Build Successful** |

---

## 8. Files Status

| File | Status |
|------|--------|
| `CreateSaleReturnRequestDto.cs` | **Updated** |
| `CustomerService.cs` | **Reviewed** |
| `CreateSalePaymentRequestDto.cs` | **Reviewed** |
| `SaleService.cs` | **Pending** |

---

## 9. Next Working Session

**File:** `SalesManagement.BLL/Services/SaleService.cs`
**Method:** `CreateReturnAsync()`

### Next tasks

- [ ] **`RefundPaidAmount` validation**
- [ ] **`RefundPaymentMethod` validation**
- [ ] **Due Adjustment calculation**
- [ ] **Maximum Refund calculation**
- [ ] Create a **`CustomerFinancialTransaction` of Type 2**
- [ ] Make sure the work runs in a **database transaction**
- [ ] **Build the solution**
- [ ] **Swagger API testing**
- [ ] **Customer Ledger verification**

### The planned flow of `CreateReturnAsync()` (Proposed)

```
1. Start a database transaction
2. Lock the sale row and reload it (the same technique used for payments)
3. Validate the returned items (the returnable quantity) and calculate the Return Amount
4. Get the customer's Outstanding Due
5. Due Adjustment     = smaller of (Return Amount, Outstanding Due)
6. Maximum Refundable = Return Amount - Due Adjustment
7. Validate the refund:
      RefundPaidAmount > Maximum Refundable           ->  reject
      RefundPaidAmount > 0 and no RefundPaymentMethod ->  reject
8. Customer Advance = Maximum Refundable - RefundPaidAmount
9. Restore the stock (only for items in Normal condition)
10. Save the return, and update the sale's due amounts
11. Ledger: one Sale Return credit for the FULL Return Amount
12. If RefundPaidAmount > 0: one Refund Paid debit (the CustomerFinancialTransaction of Type 2), with RefundPaymentMethod
13. Commit the transaction (roll back everything if any step fails)
```

### Test plan for Swagger (Proposed)

| Test | Request | Expected result |
|------|---------|-----------------|
| **Case A** | Return 1,000, due 400, refund 300 | Due adjusted 400, **Refund Paid 300**, **advance 300** |
| **Case B** | Same, refund 0 | Advance **600**, **no Refund Paid** transaction |
| **Case C** | Refund 600 | Advance **0** |
| **Case D** | Refund 700 | **HTTP 400** (above the maximum refundable), and nothing saved |
| **Case E** | Return 300, due 400 | Due adjustment 300, **due left 100**, refund must be 0 |
| **Method rule** | Refund 300 **without** a `RefundPaymentMethod` | **HTTP 400** |
| **Method rule** | Refund 0 **without** a `RefundPaymentMethod` | Accepted |
| **Damaged item** | A damaged return | Accounting as above, but **the stock is not restored** |
| **Atomicity** | A failing request | **No ledger entry, no stock change** |

### Customer Ledger verification (Proposed)

| Check | Expected |
|-------|----------|
| The ledger has **one** Sale Return **credit** for the **full return amount** | Yes |
| There is **no separate due-adjustment** credit | Yes |
| **Refund Paid** appears **only when a refund was paid**, with the **right amount** | Yes |
| **Running balance** after the return | `Previous Balance − Return Amount + Refund Paid` (for case A: `400 − 1,000 + 300 = −300`, an advance of 300) |
| The balance **agrees** with the customer's due or advance shown in the customer screen | Yes |

---

## 10. Final Status

- Today, the **Customer Ledger** and the **Sale Payment** review were completed.
- The **refund business rules** of Sale Return were defined, and the **DTO** was updated.

| Item | Status |
|------|--------|
| **Current status** | **Phase 04: In Progress** |
| **Next step** | **Implement the refund accounting in `SaleService.CreateReturnAsync()`** |

**Documentation date:** 27 December 2026

---

## Summary

- **Customer Ledger** (`CustomerService.cs`): **Sale** and **Refund Paid** and **Manual Debit** are **debits**. **Payment**, **Sale Return**, **Advance Received**, and **Manual Credit** are **credits**. `Running Balance = Previous Balance + Debit − Credit`. The existing logic stays unchanged.
- **Key decision:** the **full Sale Return amount is credited once**. The **due adjustment is not credited again**, which avoids **double counting**.
- **Sale Payment audit:** the methods are **Cash, Bank, bKash, and Nagad**. The database audit found **no mismatch, invalid date, orphan, duplicate, or invalid paid amount**.
- **Sale Return rules:** first **adjust the outstanding due**, keep the **extra as a customer advance**, record **Refund Paid** only for a **real refund**, and never let the refund exceed the **maximum refundable** amount. Example: return 1,000, due 400, refund 300, **advance 300**.
- **Refund Payment Method:** `PaymentMethod` (the return) and `RefundPaymentMethod` (the refund) are **separate**, because they are **different business events**, so each method's balance stays correct.
- **DTO:** `CreateSaleReturnRequestDto.cs` now has **`RefundPaidAmount`** and **`RefundPaymentMethod`** with the validation rules. The **service-level validation** is **pending**.
- **Build:** **5 succeeded, 0 failed.** **Next:** implement the refund accounting in **`SaleService.CreateReturnAsync()`**, then test in Swagger and verify the Customer Ledger.