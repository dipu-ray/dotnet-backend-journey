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
- [Summary](#summary)

---

## 1. Today's Work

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

### Rules

| # | Rule |
|---|------|
| 1 | **First, the customer's outstanding due is adjusted** |
| 2 | **Any extra return amount stays as a Customer Advance** |
| 3 | If a **refund is actually paid**, **only that amount** is recorded as **Refund Paid** |
| 4 | If **no refund** is paid, **no Refund Paid transaction** is created |
| 5 | The **refund amount cannot exceed the Maximum Refundable Amount** |

---

## 5. Refund Payment Method Decision

**Final decision:** the **Return `PaymentMethod`** and the **`RefundPaymentMethod`** are **kept separate**.

**Why:** **accepting the return** and **paying the actual refund** are **two different business events**. They can happen **in different ways**, and the money moves **at different times**.

### Example

| Field | Value |
|-------|-------|
| Return `PaymentMethod` | **Cash** |
| `RefundPaymentMethod` | **bKash** |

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

---

## Summary

- **Customer Ledger** (`CustomerService.cs`): **Sale** and **Refund Paid** and **Manual Debit** are **debits**. **Payment**, **Sale Return**, **Advance Received**, and **Manual Credit** are **credits**. `Running Balance = Previous Balance + Debit − Credit`. The existing logic stays unchanged.
- **Key decision:** the **full Sale Return amount is credited once**. The **due adjustment is not credited again**, which avoids **double counting**.
- **Sale Payment audit:** the methods are **Cash, Bank, bKash, and Nagad**. The database audit found **no mismatch, invalid date, orphan, duplicate, or invalid paid amount**.
- **Sale Return rules:** first **adjust the outstanding due**, keep the **extra as a customer advance**, record **Refund Paid** only for a **real refund**, and never let the refund exceed the **maximum refundable** amount. Example: return 1,000, due 400, refund 300, **advance 300**.
- **Refund Payment Method:** `PaymentMethod` (the return) and `RefundPaymentMethod` (the refund) are **separate**, because they are **different business events**, so each method's balance stays correct.
- **DTO:** `CreateSaleReturnRequestDto.cs` now has **`RefundPaidAmount`** and **`RefundPaymentMethod`** with the validation rules. The **service-level validation** is **pending**.
- **Build:** **5 succeeded, 0 failed.** **Next:** implement the refund accounting in **`SaleService.CreateReturnAsync()`**, then test in Swagger and verify the Customer Ledger.