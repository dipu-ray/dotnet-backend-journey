# Sales Management System: Daily Development Log

**Date:** 26 December 2026
**Current phase:** Phase 01, Backend Foundation
**Activity:** Final Audit and API Testing
**Technology:** .NET 10, ASP.NET Core, EF Core 10, SQL Server
**Architecture:** Layered Architecture
**Status:** Final Audit in progress, about 90% (a rough estimate)

> **About this document:** the work, the test data, the results, the rules, and the remaining tasks come from today's development log. Sections marked **Illustrative** or **Proposed** add explanations, example queries, and suggestions. The real code and column names in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Today's Work](#1-todays-work)
- [2. Sales Management Testing](#2-sales-management-testing)
- [3. Purchase Management Testing](#3-purchase-management-testing)
- [4. Purchase Return Testing](#4-purchase-return-testing)
- [5. Build Verification](#5-build-verification)
- [6. Important Business Rules Verified](#6-important-business-rules-verified)
- [7. Remaining Phase 01 Tasks](#7-remaining-phase-01-tasks)
- [8. Current Project Status](#8-current-project-status)
- [Summary](#summary)

---

## 1. Today's Work

The main work of today was to **continue the Phase 01 Backend Final Audit**.

**Completed activities**

| # | Activity |
|---|----------|
| 1 | **Sale Payment** and **Sale Return** API verification |
| 2 | **Sales Controller Delete** API testing |
| 3 | **Purchase Controller** validation audit |
| 4 | **Purchase creation** and **payment** testing |
| 5 | **Purchase cancellation** and **settlement** verification |
| 6 | **Purchase Return** business logic testing |
| 7 | **DTO validation** testing |
| 8 | **Supplier Ledger** verification |

---

## 2. Sales Management Testing

### 2.1 Sale Return and Payment

**Verified**

| # | Verification |
|---|--------------|
| 1 | **Normal** and **Damaged** Sale Return |
| 2 | **Partial Return** and **Excess Return prevention** |
| 3 | **Fully Returned** and **Cancelled** Sale validation |
| 4 | **Sale Payment after a partial return** |
| 5 | **Outstanding Due** calculation |
| 6 | **Return history** and **individual return** retrieval |
| 7 | **Normal return restores the stock**, and a **damaged return does not** |

**Test example**

| Field | Value |
|-------|-------|
| Sale ID | `18` |
| Invoice | `INV-PAY-CASH-001` |
| Return ID | `8` |
| Product | Keyboard |
| Quantity | `0.50` |
| **Return Amount** | `350` |
| **Refund Amount** | `350` |
| **Stock** | `0.50 → 1.00` |

**Reading the example**

| Item | Calculation |
|------|-------------|
| Return amount | `0.50 × 700 (the original selling price) = 350` |
| Refund | The whole return amount (`350`) is refunded |
| Stock | A **normal-condition** return **adds the returned quantity back**: `0.50 + 0.50 = 1.00` |

> The quantity `0.50` shows that **quantities can be fractional** (decimal), so the stock and the return validations must work with decimal values.

**Rules checked**

| Rule | Behavior |
|------|----------|
| **Return quantity** | Cannot exceed `Sold Quantity − Already Returned Quantity` |
| **Normal condition** | The returned quantity **goes back to stock** |
| **Damaged condition** | The returned quantity **does not go back to stock** |
| **Fully returned or cancelled sale** | A new return is **rejected** |
| **Payment after a partial return** | The payment is checked against the **outstanding due**, which now reflects the return |

### 2.2 Sales Controller Delete

| Scenario | Result | Meaning |
|----------|--------|---------|
| **Invalid Sale ID** | **HTTP 400** | The request is invalid (for example an ID of zero or less) |
| **Nonexistent Sale** | **HTTP 404** | No sale with that ID |
| **Returned or Cancelled Sale Delete** | **HTTP 409** | **Conflict**: the sale's state does not allow deleting |
| **Eligible Sale Delete** | **HTTP 200** | Deleted successfully |
| **Deleted Sale Retrieval** | **HTTP 404** | The deleted sale can no longer be found |

**Result:** the **Sales Controller Delete tests passed.**

| Code | When it is used |
|------|-----------------|
| **200 OK** | The operation succeeded |
| **400 Bad Request** | The **input is invalid** |
| **404 Not Found** | The **record does not exist** |
| **409 Conflict** | The record exists, but **its current state does not allow the action** |

---

## 3. Purchase Management Testing

`PurchaseController.cs` was reviewed, and **all major endpoints** were tested.

### 3.1 Purchase Creation

**Test purchase:** `PUR-PHASE01-CREATE-TEST-001`

| Field | Value |
|-------|------:|
| Purchase ID | `12` |
| Supplier ID | `2` |
| Product | Keyboard |
| Quantity | `2` |
| **Total Amount** | `1000` |
| **Discount** | `100` |
| **Net Amount** | `900` |
| **Paid Amount** | `500` |
| **Due Amount** | `400` |

**Result:** **HTTP 201** (Created).

**Calculation**

```
Net Amount = Total Amount - Discount = 1000 - 100 = 900
Due Amount = Net Amount - Paid Amount = 900 - 500 = 400
```

**Validation tests also performed**

| Validation | Tested |
|------------|--------|
| **Duplicate invoice** | Yes |
| **Invalid supplier** and **invalid product** | Yes |
| **Quantity** | Yes |
| **Price** | Yes |
| **Discount** | Yes |
| **Payment** | Yes |
| **Invoice number** | Yes |
| **Notes** | Yes |
| **Empty items** | Yes |

### 3.2 Purchase Payment

**Purchase ID 12**

| Stage | Paid | Due |
|-------|-----:|----:|
| **Before payment** | 500 | 400 |
| **After payment of 100** | 600 | 300 |
| **After payment of 300** | 900 | **0** |

**Verified**

| # | Rule |
|---|------|
| 1 | A payment **cannot exceed the outstanding due** |
| 2 | A **fully paid** purchase **cannot receive extra payments** |
| 3 | A **cancelled** purchase **cannot receive payments** |
| 4 | **Invalid payment amounts and methods** are rejected |

### 3.3 Purchase Cancellation

Both **settlement types** were tested.

| Settlement type | Meaning |
|-----------------|---------|
| **`1` = Refund** | The supplier **returns the money** that was paid |
| **`2` = Supplier Credit / Advance** | The money paid is **kept as an advance** with the supplier, to be used for **future purchases** |

**Cancellation of Purchase ID 4 and Purchase ID 12** was tested successfully. **Purchase ID 12 was cancelled with Settlement Type 2.**

**Supplier Ledger verification confirmed**

| Ledger item | Value |
|-------------|------:|
| **Advance Increase** | **900** |
| **Closing Advance** | **4300** |
| **Closing Payable** | **20500** |

**The supplier advance was recorded correctly.**

**Reading the result (Illustrative)**

| Point | Explanation |
|-------|-------------|
| Purchase 12 had been **fully paid** (900 paid, due 0) | Cancelling it returns the **goods** (stock reversed) |
| With **Settlement Type 2** | The **900 already paid** becomes a **supplier advance** instead of a cash refund |
| **Advance Increase = 900** | Matches the paid amount of the purchase |
| **Closing Advance = 4300** | The supplier's **total advance** after the increase (so it was 3400 before) |
| **Closing Payable = 20500** | What is still owed to the supplier. **This purchase had no due left**, so the cancellation does not change it |

**Payable vs advance**

| Term | Meaning |
|------|---------|
| **Payable** | Money **we owe the supplier** (unpaid purchases) |
| **Advance** | Money **we paid in excess**, which the supplier holds for us |

---

## 4. Purchase Return Testing

`CreatePurchaseReturnRequestDto.cs` was reviewed, and the **Purchase Return APIs** were tested.

### 4.1 Purchase Return Verification

| # | Verification |
|---|--------------|
| 1 | **Normal** Purchase Return |
| 2 | **Damaged** Purchase Return |
| 3 | **Excess return prevention** |
| 4 | **Return history** retrieval |
| 5 | **Stock reduction** after a return |
| 6 | **Due adjustment** and **settlement** calculation |

**Test:** Purchase ID `9` (`PUR-DAMAGE-TEST-001`)

| Field | Value |
|-------|------:|
| Return ID | `9` |
| Return Quantity | `1` |
| **Return Amount** | `1000` |
| **Due Adjusted** | `1000` |
| **Remaining Settlement** | `0` |

**Stock changed from `1` to `0`.**

**Both Normal and Damaged Purchase Returns correctly reduced the stock.**

**How the settlement works (Illustrative)**

```
Return Amount        = 1000
Due Adjusted         = 1000     (first, the return reduces what we still owe the supplier)
Remaining Settlement = Return Amount - Due Adjusted = 1000 - 1000 = 0
```

| Step | Meaning |
|------|---------|
| 1. **Due adjustment** | The returned goods **reduce the purchase due** first |
| 2. **Remaining settlement** | Only what is **left after the due** is settled as a **refund or a supplier credit** (by the chosen settlement type) |
| This test | The due (1000) was **equal to the return amount**, so **nothing remained to settle** |

### 4.2 Sale Return vs Purchase Return: stock

| Return | Normal condition | Damaged condition |
|--------|------------------|-------------------|
| **Sale Return** (a customer returns goods) | Stock **increases** | Stock **does not increase** |
| **Purchase Return** (we return goods to the supplier) | Stock **decreases** | Stock **decreases** (the goods leave the farm or shop either way) |

### 4.3 DTO Validation

**Verified**

| Validation | Result |
|------------|--------|
| **Invalid Purchase ID** | Rejected |
| **Invalid Settlement Type** | Rejected |
| **Empty Items** | Rejected |
| **`ReturnReason` minimum length 3** | Enforced |
| **`ReturnReason` maximum length 500** | Enforced |
| **Invalid quantity and condition** | Rejected |

**Maximum length test:** a **501-character `ReturnReason`** was generated with **PowerShell**.

```powershell
$reason = "a" * 501          # a string of 501 characters
$reason.Length               # 501
```

**Result:** **HTTP 400**, with the **expected maximum-length validation error**.

| Test | Length | Expected |
|------|-------:|----------|
| Too short | 2 | HTTP 400 |
| **Minimum** | 3 | Accepted |
| **Maximum** | 500 | Accepted |
| Too long | **501** | **HTTP 400** (tested) |

### 4.4 Purchase Return History Endpoint

```http
GET /api/Purchase/{purchaseId}/returns
```

| Case | Result |
|------|--------|
| **Existing Purchase** | **HTTP 200** |
| **Invalid Purchase ID** | **HTTP 400** |
| **Nonexistent Purchase** | **HTTP 404** |

**A controller correction was made** so that the endpoint returns **HTTP 404 for a nonexistent purchase** (before, a purchase that does not exist could not be told apart from a purchase with no returns).

---

## 5. Build Verification

| Activity | Result |
|----------|--------|
| **Sale Service updates** | 3 succeeded, 0 failed |
| **Purchase Controller update** | 1 succeeded, 0 failed |
| **Purchase Return DTO update** | 5 succeeded, 0 failed |

> **The final full Solution Build is still pending.**

---

## 6. Important Business Rules Verified

| # | Rule |
|---|------|
| 1 | **Duplicate Purchase Invoice Numbers are rejected** |
| 2 | **Purchase Payment cannot exceed the outstanding due** |
| 3 | A **cancelled Purchase cannot receive payments** |
| 4 | **Purchase Cancellation supports Refund and Advance** |
| 5 | **Supplier Advance is reflected in the Supplier Ledger** |
| 6 | **Purchase Return cannot exceed the remaining quantity** |
| 7 | **Both Normal and Damaged Purchase Returns reduce the stock** |
| 8 | **Sale Return restores stock only for Normal condition** |
| 9 | **Return Due Adjustment is reflected in the responses** |
| 10 | **`ReturnReason` validation enforces 3 to 500 characters** |

---

## 7. Remaining Phase 01 Tasks

| # | Task |
|---|------|
| 1 | Complete the **Purchase Controller and Service audit** |
| 2 | Test the **Purchase Return Notes maximum length** |
| 3 | Complete **Purchase regression testing** |
| 4 | **Investigate two Inventory Ledger discrepancies** |
| 5 | Complete the **stock consistency checks** |
| 6 | Verify **Customer Due and Payment calculations** |
| 7 | Complete the **concurrency regression tests** |
| 8 | Perform the **final Solution Build** |
| 9 | Verify the **EF Core pending model changes** |
| 10 | Complete the **final documentation** and **formally close Phase 01** |

### Notes for the open items (Proposed)

**Test for the Notes maximum length (item 2)**
```powershell
$notes = "n" * 501                       # a string longer than the maximum
$body = @{
    purchaseId     = 9
    settlementType = 1
    returnReason   = "Damaged goods"
    notes          = $notes
    items          = @( @{ productId = 3; quantity = 1; condition = 2 } )
} | ConvertTo-Json -Depth 5
# send the request with the body, and expect HTTP 400 with the maximum-length message
```
(The field names and values are **examples**: use the real DTO.)

**Investigating the two Inventory Ledger discrepancies (item 4)**

| Step | What to do |
|------|------------|
| 1 | **Find the two products**: compare each product's **current stock** with the **balance calculated from the inventory transactions** |
| 2 | For each one, **list the transactions** and the **related sales, purchases, and returns** in date order |
| 3 | Find **the stock change that has no inventory transaction** (or the other way round) |
| 4 | Fix the **cause** (for example a flow that changes the stock without recording a transaction), then correct the data in a controlled way |

**Comparison query (Illustrative, adjust the names and the sign rules)**
```sql
SELECT
    p.Id,
    p.Name,
    p.CurrentStock,
    ISNULL(SUM(CASE t.TransactionType
                   WHEN 1 THEN  t.Quantity       -- Stock In
                   WHEN 2 THEN -t.Quantity       -- Stock Out
                   WHEN 3 THEN  t.Quantity       -- Adjustment (signed)
               END), 0) AS LedgerBalance
FROM Products p
LEFT JOIN InventoryTransactions t ON t.ProductId = p.Id
GROUP BY p.Id, p.Name, p.CurrentStock
HAVING p.CurrentStock <> ISNULL(SUM(CASE t.TransactionType
                                        WHEN 1 THEN  t.Quantity
                                        WHEN 2 THEN -t.Quantity
                                        WHEN 3 THEN  t.Quantity
                                    END), 0);
```

**Possible causes of a discrepancy**

| Possible cause | Check |
|----------------|-------|
| A **sale, purchase, or return** changed the stock **without** an inventory transaction | Compare the sales, purchases, and returns of the product with its transactions |
| **Test data was edited directly** in SQL Server (for example a restored test record) | Look for stock values that do not match any transaction |
| **Decimal quantities** (for example `0.50`) and rounding | Check the data type and precision of the quantity columns |
| **Opening stock** was entered before the inventory module existed | Check whether an opening transaction exists |

---

## 8. Current Project Status

| Item | Details |
|------|---------|
| **Phase** | **Phase 01, Backend Foundation** |
| **Status** | **Final Audit in progress** |
| **Estimated progress** | **About 90%** (a rough estimate) |
| **Next task** | **Continue the Purchase Return Validation Audit** |

> **Note:** Phase 01 must be **formally completed before starting Phase 02, Product Management.**

### Today's coverage

```
Sales:      Return ✔  Payment ✔  Delete ✔
Purchases:  Create ✔  Payment ✔  Cancel (Refund, Advance) ✔  Return ✔  DTO validation ✔
Ledgers:    Supplier Ledger ✔   Inventory Ledger (2 discrepancies to investigate)
Build:      partial builds ✔    final full build (pending)
```

---

## Summary

- **Sales:** **normal and damaged returns**, **partial and excess returns**, and **payment after a partial return** were verified. A normal return restores the stock (example: Sale 18, Return 8, `0.50 × 700 = 350`, stock `0.50 → 1.00`), and a damaged return does not. The **Sales Controller Delete** gives **400, 404, 409, and 200** as expected.
- **Purchases:** **creation** (`1000 − 100 = 900` net, paid 500, due 400, HTTP 201), **payments** (due `400 → 300 → 0`), and **cancellation** with both settlement types were tested. Cancelling **Purchase 12 with Settlement Type 2** raised the supplier advance by **900** (closing advance **4300**, closing payable **20500**).
- **Purchase Returns:** **normal and damaged** returns **reduce the stock**, **excess returns are prevented**, and the **due adjustment** reduces what is owed first (Return 9: amount 1000, due adjusted 1000, remaining settlement 0, stock `1 → 0`). **`ReturnReason`** accepts **3 to 500** characters (**501 gives HTTP 400**). The **returns history endpoint** now gives **404** for a nonexistent purchase.
- **Build:** the partial builds **succeeded**. The **final full solution build is pending.**
- **Phase 01** is at **about 90%**. **Remaining:** the purchase audit and regression, the **two inventory ledger discrepancies**, stock and customer due checks, concurrency regression, the **final build**, the **EF Core pending model changes check**, and the **formal closure**. Then **Phase 02, Product Management** can begin.