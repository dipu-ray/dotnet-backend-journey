# Sales Management System: Development Documentation

**Date:** 24 December 2026
**Phase:** Phase 01, Backend Foundation (Final Audit)
**Focus:** Sales Module concurrency protection and automated integration testing
**Status:** Phase 01 in progress. Phase 01 has **not** been formally declared complete.

> **About this document:** the work, the tests, the results, and the pending tasks come from today's development notes. Sections marked **Illustrative** or **Proposed** add explanations, code sketches, and suggestions. The real code in the project may differ, so confirm it against the source.

## Table of Contents
- [1. Today's Work Summary](#1-todays-work-summary)
- [2. The Problem: Concurrent Requests](#2-the-problem-concurrent-requests)
- [3. SaleService Improvements](#3-saleservice-improvements)
- [4. Automated Integration Testing](#4-automated-integration-testing)
- [5. Final Build and Test Result](#5-final-build-and-test-result)
- [6. Current Phase 01 Status](#6-current-phase-01-status)
- [7. Pending Tasks](#7-pending-tasks)
- [8. Next Development Session](#8-next-development-session)
- [Summary](#summary)

---

## 1. Today's Work Summary

As part of the **Phase 01 Final Audit**, today's work covered **concurrency protection** and **automated integration testing** for the **Sales Module**.

**Main goal:** make sure that when **several requests arrive at the same time for the same Sale**, the **payment**, the **delete**, and the **due amount** are **never changed incorrectly**.

| # | Work item | Result |
|---|-----------|--------|
| 1 | **Row locking** (`UPDLOCK`, `HOLDLOCK`) added to `AddPaymentAsync()` | Done |
| 2 | **Entity refresh** (`ReloadAsync()`) added after the lock | Done |
| 3 | Latest `PaidAmount` and `DueAmount` **verified before a payment** | Done |
| 4 | **Row locking and entity refresh** added to `DeleteAsync()` | Done |
| 5 | **Sale delete control** using the payment history and the sale return history | Done |
| 6 | **Two concurrency integration tests** created | **Passed** |
| 7 | Solution build | **Successful** |

---

## 2. The Problem: Concurrent Requests

### What is a race condition?

A **race condition** happens when **two requests work on the same data at the same time**, and the result **depends on which one is faster**. Each request **reads** the data, **checks** it, and then **saves**, but the other request can **change the data in between**.

### Example without protection: two payments

A sale has a **net amount of 1000** and **nothing paid yet**. Two payments arrive together: **700** and **500**.

| Step | Request A (700) | Request B (500) |
|------|-----------------|-----------------|
| 1 | Reads the sale: paid `0`, due `1000` | Reads the sale: paid `0`, due `1000` |
| 2 | Checks: `700 <= 1000` (OK) | Checks: `500 <= 1000` (OK) |
| 3 | Saves: paid `700` | Saves: paid `500` (or `1200`, depending on the save) |
| **Result** | **Total paid 1200, due −200** | **Wrong: more than the sale amount** |

Both requests passed the check because **each one read the old data**. This is the **"check, then act"** problem.

### Other risks on the same sale

| Risk | What could go wrong |
|------|---------------------|
| **Payment and delete together** | The sale is deleted while a payment is being saved, leaving a **payment without a sale** or a **deleted sale that has payment history** |
| **Two payments together** | The **total paid exceeds the net amount** and the **due becomes negative** |
| **Stale data** | A request validates against **old values** held in memory |

### The solution: lock the row

The protection makes the requests for the same sale **take turns**. The second request **waits** until the first one finishes, and then works with the **latest data**.

```
Request A:  lock the sale row -> read -> check -> save -> commit (the lock is released)
Request B:  wait .............................................. -> lock -> read (fresh data) -> check -> save
```

---

## 3. SaleService Improvements

**File:** `SalesManagement.BLL/Services/SaleService.cs`

### Important changes

| # | Change | Purpose |
|---|--------|---------|
| 1 | In **`AddPaymentAsync()`**, SQL Server **`UPDLOCK`** and **`HOLDLOCK`** are used to **lock the Sale row** | Only **one payment at a time** can work on the sale |
| 2 | **`ReloadAsync()`** is added **after taking the lock** | Refreshes the **old data held by the EF Core Change Tracker** |
| 3 | The **latest `PaidAmount` and `DueAmount`** are checked **before the payment** | The check uses the **current** values, not old ones |
| 4 | **`DeleteAsync()`** gets the **same row locking and entity refresh** | A delete cannot overlap with a payment |
| 5 | **Sale delete is controlled** by the **payment history** and the **sale return history** | A sale with payments or returns cannot be deleted |

### What the lock hints do

| Hint | Meaning |
|------|---------|
| **`UPDLOCK`** | Takes an **update lock** on the row. Another transaction that also wants to **update or lock** that row must **wait** |
| **`HOLDLOCK`** | Keeps the lock **until the end of the transaction** and gives **serializable** protection (the same as `SERIALIZABLE`) |

> A lock is **only held inside a transaction**. It is **released at commit or rollback**, so the transaction must **start before** the lock is taken.

### Why `ReloadAsync()` is needed

EF Core keeps the entities it has loaded in the **Change Tracker**. If the sale is **already tracked**, a new query **does not overwrite its values** with the fresh database values. So after taking the lock, the entity must be **reloaded**, or the check could still use **old values**.

### Payment flow (Illustrative)

```csharp
public async Task<PaymentResultDto> AddPaymentAsync(int saleId, AddPaymentRequest request)
{
    await using var transaction = await _context.Database.BeginTransactionAsync();   // locks live inside a transaction

    // 1. Lock the Sale row until the transaction ends
    var sale = await _context.Sales
        .FromSqlInterpolated($"SELECT * FROM Sales WITH (UPDLOCK, HOLDLOCK) WHERE Id = {saleId}")
        .FirstOrDefaultAsync();

    if (sale == null)
        throw new KeyNotFoundException("Sale not found.");

    // 2. Refresh the entity: the Change Tracker may hold older values
    await _context.Entry(sale).ReloadAsync();

    // 3. Validate with the LATEST PaidAmount and DueAmount
    if (request.Amount <= 0)
        throw new ArgumentException("Payment amount must be greater than zero.");

    if (request.Amount > sale.DueAmount)
        throw new InvalidOperationException("Payment cannot exceed the outstanding due amount.");

    // 4. Save the payment and update the sale
    sale.PaidAmount += request.Amount;
    sale.DueAmount   = sale.NetAmount - sale.PaidAmount;
    _context.SalePayments.Add(new SalePayment { SaleId = sale.Id, Amount = request.Amount, /* method, date */ });

    await _context.SaveChangesAsync();
    await transaction.CommitAsync();                  // the lock is released here
    return /* the payment result */;
}
```

### Delete flow (Illustrative)

```csharp
public async Task DeleteAsync(int saleId)
{
    await using var transaction = await _context.Database.BeginTransactionAsync();

    var sale = await _context.Sales
        .FromSqlInterpolated($"SELECT * FROM Sales WITH (UPDLOCK, HOLDLOCK) WHERE Id = {saleId}")
        .FirstOrDefaultAsync();

    if (sale == null)
        throw new KeyNotFoundException("Sale not found.");          // -> 404 NotFound

    await _context.Entry(sale).ReloadAsync();

    bool hasPayments = await _context.SalePayments.AnyAsync(p => p.SaleId == saleId);
    bool hasReturns  = await _context.SaleReturns.AnyAsync(r => r.SaleId == saleId);

    if (hasPayments || hasReturns)
        throw new InvalidOperationException(
            "A sale with payment or return history cannot be deleted.");   // -> 409 Conflict

    // ...delete the sale (restore the stock, and so on), then:
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
```

### The rules after the change

| Rule | Behavior |
|------|----------|
| A payment is **checked against the latest due amount** | The total paid **never exceeds the net amount** |
| A delete **checks the payment and return history** after taking the lock | A sale that just received a payment **cannot be deleted** |
| Payment and delete on the same sale are **serialized** | They **cannot both succeed** |

---

## 4. Automated Integration Testing

**Project:** `SalesManagement.Tests`
**File:** `SalesManagement.Tests/Integration/SaleConcurrencyTests.cs`

Two important tests were created and completed.

### Why integration tests (and a real database)

| Point | Explanation |
|-------|-------------|
| **Concurrency needs the real thing** | The behavior depends on **SQL Server's locking**, so the tests must run against a **real SQL Server database** (for example LocalDB) |
| **Not a unit test** | A unit test with a fake repository cannot reproduce two requests competing for a lock |
| **In-memory provider** | The EF Core **in-memory provider does not support SQL locks**, so it cannot prove this protection |
| **Whole path** | The test sends **real HTTP requests** through the API, the service, and the database |

### Test 1: Payment vs Delete Concurrency

**Scenario:** a **Payment request** and a **Delete request** are sent **at the same time** for the **same Sale**.

**Expected behavior**

| Which request wins the lock first | Payment result | Delete result |
|-----------------------------------|----------------|---------------|
| **Payment first** | **Success** | **Conflict** (the sale now has payment history) |
| **Delete first** | **NotFound** (the sale is gone) | **Success** |
| Both succeed | **Not allowed** | **Not allowed** |

> **The two operations can never both succeed.**

**Result: Passed**

### Test 2: Concurrent Payments vs Sale Due

**Scenario:** a Sale has a **Net Amount of 1000**. **Two payments, 700 and 500, are sent at the same time.**

**Expected behavior**

| Rule | Expected |
|------|----------|
| One payment succeeds | **Exactly one** |
| The other payment | Returns **Bad Request** |
| Total payment | **Never above 1000** |
| Due Amount | **Never negative** |

**Both valid outcomes are accepted:** either **700** or **500** may get the database lock **first**, so the test accepts **both** results.

| Lock order | First payment | Paid | Due | Second payment | Result |
|------------|---------------|-----:|----:|----------------|--------|
| **700 first** | 700, **succeeds** | 700 | 300 | 500 is **more than the due 300** | **Bad Request** |
| **500 first** | 500, **succeeds** | 500 | 500 | 700 is **more than the due 500** | **Bad Request** |

In **both orders**: one success, one Bad Request, the total paid is **at most 1000**, and the due is **at least 0**.

**Result: Passed**

### Test sketch (Illustrative)

```csharp
[Fact]
public async Task ConcurrentPayments_ShouldNotExceedSaleDue()
{
    var saleId = await CreateSaleAsync(netAmount: 1000);          // helper: creates the sale

    // start both requests at (almost) the same time
    var payment700 = _client.PostAsJsonAsync($"/api/Sales/{saleId}/payments",
                                             new { paymentMethod = 1, amount = 700 });
    var payment500 = _client.PostAsJsonAsync($"/api/Sales/{saleId}/payments",
                                             new { paymentMethod = 1, amount = 500 });

    var responses = await Task.WhenAll(payment700, payment500);

    // exactly one success and one Bad Request, whichever got the lock first
    Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
    Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.BadRequest));

    // the database must agree: paid <= 1000 and due >= 0
    var sale = await GetSaleAsync(saleId);
    Assert.True(sale.PaidAmount <= 1000);
    Assert.True(sale.DueAmount >= 0);
}
```

---

## 5. Final Build and Test Result

| Item | Result |
|------|--------|
| **Solution Build** | **Successful** |
| **Build Errors** | **0** |
| **Build Warnings** | **0** |
| **Integration Tests** | **2 Passed** |
| **Failed Tests** | **0** |
| **Skipped Tests** | **0** |

**Latest build:** 1 succeeded, 0 failed, 4 up-to-date, 0 skipped.

**Latest integration test run:** 2 passed, 0 failed, 0 skipped.

---

## 6. Current Phase 01 Status

**Phase 01, Backend Foundation:** **most of the work is complete**, but the **Final Audit is still in progress**.

| Area | Status |
|------|--------|
| Database, entities, and relationships | Audited |
| Repository and Unit of Work | A significant part audited |
| DTO validation | Audited |
| Controllers and services | A significant part audited |
| **Concurrency: Payment vs Delete** | **Tested and passed** |
| **Concurrency: concurrent payments** | **Tested and passed** |
| Remaining concurrency scenarios and audits | Pending (see below) |

> **Phase 01 has not been officially declared complete.** The remaining audit and the regression testing must finish first. Then Phase 01 will be closed.

---

## 7. Pending Tasks

| # | Task | Why it matters |
|---|------|----------------|
| 1 | **SaleService: Concurrent Stock Deduction Review** | Two sales of the same product at the same time must not make the stock negative |
| 2 | **Sale Return vs Delete Concurrency Review** | A return and a delete on the same sale must not both succeed |
| 3 | **Sale Payment vs Sale Return Review** | A payment and a return on the same sale must keep the amounts consistent |
| 4 | **PurchaseController and PurchaseService Final Audit** | The purchase module must meet the same standard |
| 5 | **Remaining Controllers and Services Audit** | Finish the audit of every module |
| 6 | **Automated Unit and Integration Test Review** | Check the coverage and the quality of the tests |
| 7 | **Full Solution Build and Regression Testing** | Make sure nothing that worked before is broken |
| 8 | **Phase 01 Final Checklist and Official Closure** | Close the phase formally |

### Notes for the pending reviews (Proposed)

**1. Concurrent stock deduction**

| Problem | Two sales of **1 unit** each arrive at the same time, and the stock is **1**. Both read `stock = 1`, both pass the check, and the stock becomes **−1** |
|---------|---|

| Option | How it works |
|--------|--------------|
| **Lock the product row** | Take `UPDLOCK, HOLDLOCK` on the **product rows** in the same transaction, then reload and check |
| **Atomic conditional update** | `UPDATE Products SET CurrentStock = CurrentStock - @qty WHERE Id = @id AND CurrentStock >= @qty`, and **check the number of rows affected** (zero means insufficient stock) |
| **Optimistic concurrency** | A **row version** column, and a **retry** when the update conflicts |

**Test idea:** stock `1`, two sales of `1` sent together. Expected: **one success, one Bad Request**, and the **stock is `0`, never negative**.

**2 and 3. Return vs Delete, and Payment vs Return**

| Point | Details |
|-------|---------|
| Same technique | **Lock the Sale row** in the return flow too, then **reload**, then validate |
| Return vs Delete | A return that is being saved makes the **delete fail** (the sale now has return history), and a delete that wins makes the **return fail** (not found) |
| Payment vs Return | Both must see the **latest** paid, due, and returned amounts, so the **net amount rules** stay true |

**A general caution about deadlocks:** when several resources are locked (for example a sale and its products), **always lock them in the same order** in every flow, and be ready to handle a **deadlock error** with a retry.

---

## 8. Next Development Session

| Item | Details |
|------|---------|
| **Next session** | **25 December 2026** |
| **Starting point** | **Phase 01, SaleService Concurrency Final Review** |

**Plan**
1. First verify **concurrent stock deduction**.
2. Then continue with the **remaining concurrency scenarios** (return vs delete, payment vs return).
3. Then complete the **controller and service audit**, the **regression testing**, and the **Phase 01 Final Checklist**.

---

## Summary

- **Problem:** several requests for the **same sale** at the same time could make the **payment, delete, and due amount** wrong (for example, **total paid above the net amount**, or a **deleted sale with payments**).
- **Fix in `SaleService`:** `AddPaymentAsync()` and `DeleteAsync()` now **lock the Sale row** with SQL Server **`UPDLOCK` and `HOLDLOCK`** inside a transaction, then call **`ReloadAsync()`** so the checks use the **latest data**. Payments are checked against the latest **`PaidAmount` and `DueAmount`**, and a **delete is blocked** by payment or return history.
- **Tests** (`SaleConcurrencyTests.cs`, in `SalesManagement.Tests`): **Payment vs Delete** (they cannot both succeed) and **Concurrent Payments vs Sale Due** (a sale of 1000 with simultaneous payments of 700 and 500: one succeeds, one Bad Request, total paid at most 1000, due never negative, and **both lock orders are accepted**). **Both passed.**
- **Build and tests:** **0 errors, 0 warnings, 2 integration tests passed, 0 failed, 0 skipped.**
- **Phase 01** is **still in progress**. **Next (25 December 2026):** the **SaleService concurrency final review**, starting with **concurrent stock deduction**, then **return vs delete**, **payment vs return**, the **purchase and remaining audits**, **regression testing**, and the **Phase 01 closure**.