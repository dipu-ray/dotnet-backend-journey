# Sales Management Software
## Development Documentation: 29 December 2026

**Current phase:** Phase 05, Purchase Management
**Status:** Final Validation, In Progress
**Database:** `SalesManagementDB_Test`
**Backend:** .NET 10 / EF Core 10
**API base URL:** `https://localhost:7212/api`

---

## 1. Today's Objectives

- **Re-verify** the earlier Purchase Management functionality.
- Test the **business logic** of Purchase Return and Cancellation.
- Verify the **Supplier Ledger** calculation and the **transaction ordering**.
- Check the **DateTime storage consistency**.
- Create a **verified database backup**.

---

## 2. Database Backup

A new backup was created **before today's work**.

**Backup file:** `D:\SalesManagementDB_Test_Phase05_Final.bak`

**Backup verification**
```sql
RESTORE VERIFYONLY
FROM DISK = 'D:\SalesManagementDB_Test_Phase05_Final.bak'
WITH CHECKSUM;
```

**Result:** `The backup set on file 1 is valid.`

The backup was **verified successfully**. **No restore was performed.**

---

## 3. Purchase Management Testing Summary

Together, the earlier tests and today's verification covered:

| Feature | Status |
|---------|--------|
| Purchase Create | Passed |
| Purchase List | Passed |
| Purchase Details | Passed |
| Purchase Payment | Passed |
| Payment History | Passed |
| Purchase Cancellation | Passed |
| Stock Restoration | Passed |
| Supplier Refund and Ledger | Passed |
| Purchase Return | Passed |
| Return History | Passed |
| DateTimeOffset Conversion | Passed |
| Final DateTime Audit | **In Progress** |

---

## 4. Purchase Return Test

| Item | Value |
|------|-------|
| **Purchase ID** | 1 |
| **Invoice** | `PUR-TEST-001` |
| **Supplier** | Meghna Distributors Ltd. |

One **Keyboard** was returned in **Normal condition**.

| Return result | Amount |
|---------------|-------:|
| Return ID | 1 |
| Returned quantity | 1 |
| Gross item price | 500.00 |
| Allocated discount | 12.99 |
| **Return amount** | **487.01** |
| Due adjusted amount | 487.01 |
| Remaining settlement amount | 0.00 |

```
Return Amount = Gross Item Price - Allocated Discount = 500.00 - 12.99 = 487.01
Remaining Settlement = Return Amount - Due Adjusted = 487.01 - 487.01 = 0.00
```

**Stock after the return**

| Product | Stock |
|---------|------:|
| Keyboard | 53 |
| Wireless Mouse | 55 |

The purchase **payable** and the **stock adjustment** worked correctly. The returned goods first **reduced the due**, and **nothing remained to settle**.

---

## 5. Purchase Cancellation Test

| Item | Value |
|------|-------|
| **Purchase ID** | 2 |
| **Invoice** | `PUR-CANCEL-TEST-001` |

| | Before cancellation | After cancellation |
|---|--------------------:|-------------------:|
| Net amount | 1900.00 | 1900.00 |
| Paid amount | 1000.00 | 1000.00 |
| **Due amount** | **900.00** | **0.00** |
| Purchase status | | **Cancelled (2)** |

**Settlement**

| Item | Amount |
|------|-------:|
| **Supplier refund** (the money paid is returned) | 1000.00 |
| **Payable reversal** (the unpaid due is removed) | 900.00 |

**Stock restoration** (the purchased quantities were reversed, 2 of each)

| Product | Before | After |
|---------|-------:|------:|
| Keyboard | 56 | 54 |
| Wireless Mouse | 57 | 55 |

The **Supplier Ledger closing payable** calculation was also **correct**.

---

## 6. DateTime Handling Improvements

`DateTimeOffset` is now used for the **Purchase Date** and the **Purchase Return Date**.

### Updated files

| File | Change |
|------|--------|
| `CreatePurchaseRequestDto.cs` | `PurchaseDate` is now `DateTimeOffset` |
| `CreatePurchaseReturnRequestDto.cs` | `ReturnDate` is now `DateTimeOffset?` |
| `PurchaseService.cs` | `PurchaseDate` and `ReturnDate` are **converted to UTC** before saving. A **future return date validation** is included |

### Verified API tests

| Test | Input | Database / API response |
|------|-------|-------------------------|
| Purchase Date | `2026-12-29T15:00:00+06:00` | `2026-12-29T09:00:00` |
| Purchase Return Date | `2026-12-29T15:30:00+06:00` | `2026-12-29T09:30:00Z` |

Both conversion tests **succeeded**: `15:00` in `+06:00` is `09:00` **UTC**.

> **Note:** the Purchase Date response has **no `Z`**, but the Return Date response does. A **consistent ISO 8601 output with the UTC marker** (`Z`) is recommended.

### Build result

The solution was built **after every code update**: **5 succeeded, 0 failed.**

---

## 7. Database DateTime Audit

| Table | Column | Finding |
|-------|--------|---------|
| `Purchases` | `PurchaseDate` | **Historical records need an audit** |
| `Purchases` | `CancelledAt` | UTC timestamp |
| `PurchasePayments` | `PaymentDate` | UTC timestamp |
| `PurchaseReturns` | `ReturnDate` | UTC timestamp |
| `SupplierCreditTransactions` | `TransactionDate` | UTC timestamp |
| `InventoryTransactions` | `TransactionDate` | UTC timestamp |
| `SupplierLedgerAdjustments` | `TransactionDate` | No records |

The columns use **`datetime2`**, which **does not store the time zone** by itself. So the data must be checked against the **application's timestamp policy**.

---

## 8. Historical Purchase Date Investigation

**Two old purchase records** may hold **Bangladesh local time**.

| ID | Invoice | Current date | Proposed UTC |
|---:|---------|--------------|--------------|
| 1 | `PUR-TEST-001` | 15:00 | 09:00 |
| 2 | `PUR-CANCEL-TEST-001` | 16:00 | 10:00 |

The possible correction is to **move them back 6 hours** (UTC+06:00 to UTC).

> **Important:** **no historical database record has been updated yet.**

The **payment timestamp of Purchase ID 2** was found **slightly before its `PurchaseDate`**. This must be considered **separately**. The payment timestamp **will not be changed only for this reason**.

---

## 9. Recommended Application DateTime Policy

A **consistent policy** across the whole software is proposed.

| Layer | Policy |
|-------|--------|
| **Database** | **UTC** |
| **Backend** | **UTC** |
| **API input** | **`DateTimeOffset`** |
| **API output** | **ISO 8601** |
| **Frontend display** | **Bangladesh Time (UTC+06:00)** |
| **Business reports** | **Business time zone** |

This policy must also be followed in the **Sales, Inventory, Customer, Supplier, Accounts, and Reports** modules.

---

## 10. Tomorrow's Pending Tasks

1. **Confirm** whether the **historical Purchase Date correction** is needed.
2. If **approved**, correct the **DateTime of Purchase ID 1 and 2**.
3. **Re-verify** the Supplier Ledger **chronological ordering**.
4. **Final verification** of Purchase, Payment, Return, and Cancellation.
5. Complete the **Phase 05 Final Validation**.
6. If every test result is correct, **declare Phase 05, Purchase Management, complete**.

After that, **Phase 06, Sales Management**, can start according to the roadmap.

---

## 11. Current Project Roadmap

| Phase | Module | Status |
|-------|--------|--------|
| 01 | Backend Foundation | Completed |
| 02 | Product Management | Completed |
| 03 | Inventory Management | Completed |
| 04 | Customer & Supplier | Completed |
| 05 | Purchase Management | **Final Validation In Progress** |
| 06 | Sales Management | Pending |
| 07 | Accounts & Expenses | Pending |
| 08 | Reports & Dashboard | Pending |
| 09 | Frontend Integration & Settings | Pending |

**Development principle:** every phase is **fully developed, tested, and validated** before the next phase starts.

**End of documentation: 29 December 2026**