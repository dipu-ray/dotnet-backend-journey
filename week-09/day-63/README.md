# Work Report: Farm Management Accounting and Sales Module Pagination

**Date:** 17 December 2026

Today's work:

1. **Farm Management System:** **Debit and Credit**, **Journal Voucher and Contra Voucher**, and the **Trial Balance**
2. **Sales Management System:** adding **pagination** to the **Sales module**

> **Note:** I do not have the screens or the source code, so Part 1 explains the **accounting concepts and how they work in the system**, and Part 2 explains the **pagination design** with **illustrative code**. The sections have **fill-in spaces** (`[ ... ]`) for what was actually done and found. The numbers continue the example of the previous Farm Management reports (the closing position of 15 December) and are **illustrative**.

## Table of Contents
- [1. Work Done Today](#1-work-done-today)
- [Part 1: Farm Management System: Accounting](#part-1-farm-management-system-accounting)
  - [1. Debit and Credit](#1-debit-and-credit)
  - [2. Journal Voucher and Contra Voucher](#2-journal-voucher-and-contra-voucher)
  - [3. Trial Balance](#3-trial-balance)
  - [4. From the Trial Balance to the Reports](#4-from-the-trial-balance-to-the-reports)
  - [5. Verification Checklist](#5-verification-checklist)
- [Part 2: Sales Management System: Pagination](#part-2-sales-management-system-pagination)
  - [1. Why Pagination](#1-why-pagination)
  - [2. API Design](#2-api-design)
  - [3. Backend Implementation](#3-backend-implementation)
  - [4. Frontend Integration](#4-frontend-integration)
  - [5. Compatibility with the Dashboard](#5-compatibility-with-the-dashboard)
  - [6. Testing](#6-testing)
  - [7. Verification Checklist](#7-verification-checklist)
- [Observations, Issues, and Next Steps](#observations-issues-and-next-steps)
- [Glossary](#glossary)
- [Summary](#summary)

---

## 1. Work Done Today

| # | System | Topic | What was done | Status |
|---|--------|-------|---------------|--------|
| 1 | Farm Management | **Debit and Credit** | [ ] | [Done / Issue] |
| 2 | Farm Management | **Journal Voucher** | [ ] | [ ] |
| 3 | Farm Management | **Contra Voucher** | [ ] | [ ] |
| 4 | Farm Management | **Trial Balance** | [ ] | [ ] |
| 5 | Sales Management | **Pagination in the Sales module** | [ ] | [ ] |

---

# Part 1: Farm Management System: Accounting

## 1. Debit and Credit

Every money transaction is recorded **twice**, as a **debit** in one account and a **credit** in another, for the **same amount**. This is **double-entry bookkeeping**, and it keeps the books balanced.

| Term | Meaning |
|------|---------|
| **Debit (Dr)** | The **left** side of an account |
| **Credit (Cr)** | The **right** side of an account |

> Debit and credit are **sides**. They do **not** mean "increase" or "decrease", and they are not "good" or "bad".

### The effect by account type

| Account type | Farm examples | Increases with | Decreases with |
|--------------|---------------|----------------|----------------|
| **Asset** | Cash, Bank, Customer Receivable, Feed Stock, Animals, Equipment | **Debit** | Credit |
| **Expense** | Feed, Medicine, Wages, Utilities | **Debit** | Credit |
| **Liability** | Supplier Payable, Customer Advances, Accrued Expenses | **Credit** | Debit |
| **Equity** | Owner's Capital | **Credit** | Debit |
| **Income** | Cow Sales, Milk Sales | **Credit** | Debit |

**Memory aid:** **Assets and Expenses** increase with **Debit**. **Liabilities, Equity, and Income** increase with **Credit**.

### The three traditional rules

| Account class | Rule | Example |
|---------------|------|---------|
| **Real account** (things owned: cash, stock, equipment) | **Debit** what **comes in**, **Credit** what **goes out** | Feed enters the store: **Debit** Feed Stock |
| **Personal account** (people: customers, suppliers) | **Debit** the **receiver**, **Credit** the **giver** | Supplier gives feed on credit: **Credit** Supplier Payable |
| **Nominal account** (income and expense) | **Debit** **expenses and losses**, **Credit** **incomes and gains** | Wages paid: **Debit** Wages Expense |

### How to record any transaction

```
1. Which two (or more) accounts are affected?
2. What type is each account (asset, liability, equity, income, expense)?
3. Does each account increase or decrease?
4. Apply the rule: Debit or Credit?
5. Check: total debit = total credit
```

### Farm examples

| Transaction | Debit | Credit |
|-------------|-------|--------|
| Buy feed for **15,000**, pay 5,000 cash, **10,000 on credit** | Feed Stock 15,000 | Cash 5,000, Supplier Payable 10,000 |
| Feed used by the cows, **6,000** | Feed Expense 6,000 | Feed Stock 6,000 |
| Sell a cow for **120,000**, receive 70,000, **50,000 due** | Cash 70,000, Customer Receivable 50,000 | Cow Sales Income 120,000 |
| Receive a **booking advance** of 60,000 | Cash 60,000 | Customer Advances 60,000 |
| Pay **wages** of 8,000 | Wages Expense 8,000 | Cash 8,000 |

### T-account of Cash (Illustrative)

```
                       Cash
        Debit (money in)  |  Credit (money out)
   Opening      331,000   |
   Cow sale      70,000   |  5,000   Feed purchase
   Advance       60,000   |  8,000   Wages
   Due collected  1,000   |
                 ───────  |  ───────
   Total        462,000   |  13,000
   Closing balance 449,000 Dr
```

---

## 2. Journal Voucher and Contra Voucher

A **voucher** records **one transaction**. Four types are used in the accounts.

| Voucher | Money | Used for |
|---------|-------|----------|
| **Received Voucher** | **In** (cash or bank) | Money received |
| **Expense (Payment) Voucher** | **Out** (cash or bank) | Money paid |
| **Journal Voucher** | **No cash or bank** movement | **Adjustments, corrections, and non-cash transactions** |
| **Contra Voucher** | **Between cash and bank** | Moving money between the farm's **own cash and bank accounts** |

### 2.1 Journal Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record transactions that **do not move cash or bank money** |
| **Typical uses** | **Adjusting entries** (accrued expenses, prepaid items, depreciation), **corrections and reclassification** of a wrong entry, **opening balances**, **transfers between accounts** (for example from stock to expense), and **write-offs** |
| **Typical fields** | **Voucher number**, **date**, **lines** (account, debit, credit), **narration**, optional attachment or approval |
| **Rules** | The **total debit must equal the total credit**. A journal can have **more than two lines**. It normally does **not** use the **cash or bank** account (those use the other vouchers) |
| What I did | [ ] |

**Example 1: correct a wrong entry (reclassification)**

A **vaccine purchase of 2,000** was recorded under **Feed Expense** by mistake. The **journal voucher** moves it to **Medicine Expense**. The wrong entry is **not deleted**.

| Account | Debit | Credit |
|---------|------:|-------:|
| Medicine Expense | 2,000 | |
| Feed Expense | | 2,000 |

**Example 2: an expense not yet paid (accrual)**

The **December electricity bill of 3,500** belongs to this month, but is **not paid yet**.

| Account | Debit | Credit |
|---------|------:|-------:|
| Utilities Expense | 3,500 | |
| Accrued Expenses (liability) | | 3,500 |

When the bill is **paid later**, an **Expense Voucher** debits **Accrued Expenses** and credits **Cash** (the expense is **not recorded again**).

### 2.2 Contra Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money moving between cash and bank** (or between two bank accounts) |
| **Typical uses** | **Cash deposited** into the bank, **cash withdrawn** from the bank, **bank-to-bank transfer** |
| **Typical fields** | **Voucher number**, **date**, **from account**, **to account**, **amount**, narration, reference (slip or cheque number) |
| **Rules** | **Both accounts must be cash or bank accounts**. There is **no income or expense**. The **total money of the farm does not change** |
| What I did | [ ] |

**Example 1: deposit cash into the bank**

| Account | Debit | Credit |
|---------|------:|-------:|
| Bank | 100,000 | |
| Cash | | 100,000 |

**Example 2: withdraw cash from the bank**

| Account | Debit | Credit |
|---------|------:|-------:|
| Cash | 20,000 | |
| Bank | | 20,000 |

| | Cash | Bank | Total money |
|---|-----:|-----:|------------:|
| Before | 449,000 | 0 | 449,000 |
| After the deposit (100,000) | 349,000 | 100,000 | 449,000 |
| After the withdrawal (20,000) | **369,000** | **80,000** | **449,000** |

The **total stays 449,000**: only the **place** of the money changed.

### Choosing the right voucher

| Transaction | Voucher |
|-------------|---------|
| A client pays for a cow in cash | **Received Voucher** |
| Wages are paid in cash | **Expense Voucher** |
| 100,000 is deposited into the bank | **Contra Voucher** |
| A wrong account was used in an earlier entry | **Journal Voucher** |
| An electricity bill is **owed** but not yet paid | **Journal Voucher** |
| Equipment **depreciation** | **Journal Voucher** |

---

## 3. Trial Balance

### What it is

A **Trial Balance** is a **list of all ledger accounts with their closing balances**, in two columns: **debit** and **credit**. Its main check is simple:

```
Total of the Debit balances  =  Total of the Credit balances
```

| Item | Details |
|------|---------|
| **Purpose** | Check that the **ledger is arithmetically balanced**, and prepare the **final reports** |
| **Columns** | **Account name**, **debit balance**, **credit balance** |
| **Date** | A **date or period** (the balance **as at** that date) |
| **Debit balances** | Assets and expenses |
| **Credit balances** | Liabilities, equity, and income |
| What I checked | [ ] |

### How it is prepared

```
1. Take the closing balance of every ledger account
2. Put debit balances in the Debit column, credit balances in the Credit column
3. Add each column
4. Compare the two totals
```

### Example: Trial Balance as at 17 December 2026 (Illustrative)

The balances of **15 December** are changed by today's **two contra vouchers** and **two journal vouchers**.

| Account | Debit | Credit |
|---------|------:|-------:|
| Cash | 369,000 | |
| Bank | 80,000 | |
| Customer Receivable | 51,700 | |
| Feed Stock | 30,000 | |
| Feed Expense | 11,500 | |
| Medicine Expense | 7,000 | |
| Stock Loss | 1,500 | |
| Wages Expense | 8,000 | |
| Utilities Expense | 3,500 | |
| Milk Sales Return | 300 | |
| Supplier Payable | | 20,000 |
| Customer Advances | | 60,000 |
| Accrued Expenses | | 3,500 |
| Cow Sales Income | | 270,000 |
| Milk Sales Income | | 9,000 |
| Owner's Capital | | 200,000 |
| **Total** | **562,500** | **562,500** |

**The two totals are equal (562,500)**, so the trial balance **agrees**.

### What changed from 15 December

| Voucher | Effect |
|---------|--------|
| Contra: deposit 100,000 | Cash −100,000, Bank +100,000 |
| Contra: withdraw 20,000 | Cash +20,000, Bank −20,000 |
| Journal: reclassify 2,000 | Feed Expense −2,000, Medicine Expense +2,000 |
| Journal: accrue 3,500 | Utilities Expense +3,500, Accrued Expenses +3,500 |

The **contra vouchers** change only **Cash and Bank**. The **reclassification** changes **two expense accounts** and does **not change the totals**. The **accrual** raises **both sides** by 3,500, so the trial balance still balances (**559,000 + 3,500 = 562,500**).

### What the trial balance can and cannot find

| Error | Does the trial balance show it? |
|-------|---------------------------------|
| An entry posted **on one side only** | **Yes** (the totals differ) |
| A **different amount** on the debit and the credit side | **Yes** |
| An **addition mistake** in a ledger | **Yes** |
| A **balance copied wrongly** into the trial balance | **Yes** |
| A transaction **left out completely** (both sides) | **No** |
| The **wrong account** used (for example Feed Expense instead of Medicine Expense) | **No** |
| The **same wrong amount on both sides** | **No** |
| **Debit and credit swapped** on both lines | **No** |
| Two errors that **cancel each other** | **No** |

> A balanced trial balance does **not prove that the books are correct**. It proves that **the debits equal the credits**.

### If the trial balance does not agree

| Step | Check |
|------|-------|
| 1 | Add the columns again |
| 2 | Find the **difference** (if it is **divisible by 9**, two digits may be swapped, for example 54 written as 45) |
| 3 | Check whether the **difference is the amount of one entry** (one side missing) |
| 4 | Check that **every account balance** was carried correctly |
| 5 | Check the **vouchers** of the period, one by one |

---

## 4. From the Trial Balance to the Reports

The trial balance is the **starting point** of the final reports.

**Profit Report (simple)**

| Item | Amount |
|------|-------:|
| Cow Sales Income | 270,000 |
| Milk Sales Income | 9,000 |
| Less: Milk Sales Return | −300 |
| **Net income** | **278,700** |
| Feed Expense | 11,500 |
| Medicine Expense | 7,000 |
| Stock Loss | 1,500 |
| Wages Expense | 8,000 |
| Utilities Expense | 3,500 |
| **Total expenses** | **31,500** |
| **Net profit** | **247,200** |

**Balance Sheet as at 17 December 2026**

| Assets | Amount | Liabilities and Equity | Amount |
|--------|-------:|------------------------|-------:|
| Cash | 369,000 | Supplier Payable | 20,000 |
| Bank | 80,000 | Customer Advances | 60,000 |
| Customer Receivable | 51,700 | Accrued Expenses | 3,500 |
| Feed Stock | 30,000 | Owner's Capital | 200,000 |
| | | Profit of the period | 247,200 |
| **Total** | **530,700** | **Total** | **530,700** |

**Reading it:** the **income and expense accounts** go to the **Profit Report**, and the **asset, liability, and equity accounts** (plus the profit) go to the **Balance Sheet**. Because the trial balance agrees, `Assets = Liabilities + Equity` also holds (**530,700 = 530,700**).

> This example is **simplified**. A real farm balance sheet also lists the **animals**, **equipment**, and **land**, and a profit can include the **cost of the animals sold**.

---

## 5. Verification Checklist

| Check | Result |
|-------|--------|
| Every voucher has **total debit = total credit** | [ ] |
| **Debit and credit** are applied correctly by account type | [ ] |
| **Journal Voucher** accepts **more than two lines**, and rejects an **unbalanced** entry | [ ] |
| **Journal Voucher** is used for **corrections** (the wrong entry is not deleted) | [ ] |
| **Contra Voucher** accepts **only cash and bank accounts** | [ ] |
| A **contra voucher** does not change the **total money**, and does not create income or expense | [ ] |
| The **Trial Balance** lists **all accounts** with the correct balances | [ ] |
| **Trial Balance:** total debit = total credit | [ ] |
| The **Trial Balance** changes correctly after a **journal** and a **contra** voucher | [ ] |
| **Date and period filters** work in the Trial Balance | [ ] |
| The Trial Balance **agrees with the Ledger Summary** | [ ] |
| The **Profit Report** and the **Balance Sheet** agree with the Trial Balance | [ ] |

---

# Part 2: Sales Management System: Pagination

## 1. Why Pagination

**Pagination** returns a **long list in pages** (for example 10 records at a time), instead of **all records at once**.

| Without pagination | With pagination |
|--------------------|-----------------|
| The API returns **every sale**, and the list **grows every day** | The API returns **one page** |
| **Slow** responses and **heavy** data | **Fast** responses and **small** data |
| The browser must **draw thousands of rows** | The browser draws **only the page** |
| The database reads and sends everything | The database reads **only the needed rows** |

**Where it applies:** the **Sales page** (a list that grows with every sale). It is **less needed** for short lists.

---

## 2. API Design

### Request

```http
GET /api/Sales?pageNumber=1&pageSize=10
```

| Parameter | Meaning | Rule (Proposed) |
|-----------|---------|-----------------|
| `pageNumber` | The page to return | **1 or more** (default `1`) |
| `pageSize` | The number of records per page | **1 to a maximum** (for example 100), default `10` |
| `search` (optional) | Filter by invoice number or customer name | Optional |
| Date range (optional) | Filter by sale date | Optional |

### Response (Illustrative)

```json
{
  "items": [
    { "id": 57, "invoiceNumber": "INV-057", "customerName": "Rahim", "netAmount": 1200 },
    { "id": 56, "invoiceNumber": "INV-056", "customerName": "Karim", "netAmount": 800 }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 57,
  "totalPages": 6,
  "hasPrevious": false,
  "hasNext": true
}
```

| Field | Meaning |
|-------|---------|
| `items` | The records of **this page** |
| `pageNumber` | The **current page** |
| `pageSize` | Records **per page** |
| `totalCount` | The **total** number of records (all pages) |
| `totalPages` | `ceil(totalCount / pageSize)` |
| `hasPrevious` / `hasNext` | Whether a **previous** or **next** page exists |

**Example:** 57 sales with a page size of 10 give `totalPages = ceil(57 / 10) = 6`. Pages 1 to 5 have 10 records, and **page 6 has 7**.

---

## 3. Backend Implementation

### The idea

```
1. Build the query (with the search or filters)
2. Count the total records            ->  totalCount
3. Sort the records (always)
4. Skip the records of the earlier pages, and take one page
        Skip = (pageNumber - 1) × pageSize
        Take = pageSize
5. Return the items with the paging information
```

### Paged result DTO (Illustrative)

```csharp
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public int TotalPages  => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext     => PageNumber < TotalPages;
}
```

### Service (Illustrative)

```csharp
public async Task<PagedResult<SaleResponseDto>> GetPagedAsync(
    int pageNumber, int pageSize, string? search)
{
    // validate the parameters
    pageNumber = Math.Max(pageNumber, 1);
    pageSize   = Math.Clamp(pageSize, 1, 100);

    var query = _context.Sales.AsNoTracking();          // read only, so no tracking

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(s => s.InvoiceNumber.Contains(search) ||
                                 s.Customer.Name.Contains(search));
    }

    var totalCount = await query.CountAsync();           // total before paging

    var items = await query
        .OrderByDescending(s => s.SaleDate)               // always sort
        .ThenByDescending(s => s.Id)                      // a unique tie-breaker
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(s => new SaleResponseDto
        {
            Id            = s.Id,
            InvoiceNumber = s.InvoiceNumber,
            CustomerName  = s.Customer.Name,
            NetAmount     = s.NetAmount
        })
        .ToListAsync();

    return new PagedResult<SaleResponseDto>
    {
        Items      = items,
        PageNumber = pageNumber,
        PageSize   = pageSize,
        TotalCount = totalCount
    };
}
```

### Controller (Illustrative)

```csharp
[HttpGet]
public async Task<IActionResult> GetAll(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null)
{
    var result = await _salesService.GetPagedAsync(pageNumber, pageSize, search);
    return Ok(result);
}
```

> In the layered project, the **query** can live in the **repository** (DAL), the **paging rules** in the **service** (BLL), and the **endpoint** in the **controller** (API).

### Key rules

| Rule | Why it matters |
|------|----------------|
| **Always sort** before `Skip` and `Take` | Without an order, the database can return rows in **any order**, so pages may **repeat or miss records** |
| Add a **unique tie-breaker** (for example `Id`) | Records with the **same date** keep a **stable order** |
| **Count before paging** | `totalCount` must cover **all** the records of the filter |
| **Limit `pageSize`** | Prevents a request for a huge page |
| Use **`AsNoTracking()`** for the list | A read-only list does not need change tracking |
| Return **`items` plus the paging information** | The frontend needs the totals to draw the pager |

### The SQL behind it (Illustrative)

```sql
SELECT Id, InvoiceNumber, SaleDate, NetAmount
FROM Sales
ORDER BY SaleDate DESC, Id DESC
OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;     -- page 2 with a page size of 10
```

An **index** on `SaleDate` (and `Id`) helps the sorting and the paging stay fast as the data grows.

---

## 4. Frontend Integration

The Sales page (`sales.html` and `js/sales.js`) must **ask for one page**, **show the pager**, and **reload** when the user changes the page.

### Pager features

| Feature | Details |
|---------|---------|
| **Previous / Next** buttons | Disabled on the **first** and **last** page |
| **Page numbers** | Optional, with the **current page highlighted** |
| **Page size selector** | For example 10, 25, 50 |
| **Summary text** | "Showing 11–20 of 57" |
| **Design** | Keep the existing **Liquid Glass** design |

### Frontend logic (Illustrative)

```javascript
const API_BASE_URL = "https://localhost:7212/api";
const state = { page: 1, pageSize: 10, search: "" };

async function loadSales() {
    const params = new URLSearchParams({
        pageNumber: state.page,
        pageSize: state.pageSize
    });
    if (state.search) params.append("search", state.search);

    const response = await fetch(`${API_BASE_URL}/Sales?${params}`);
    if (!response.ok) throw new Error("Failed to load sales.");

    const result = await response.json();
    renderTable(result.items);
    renderPager(result);
}

function renderPager(result) {
    const from = result.totalCount === 0 ? 0 : (result.pageNumber - 1) * result.pageSize + 1;
    const to   = Math.min(result.pageNumber * result.pageSize, result.totalCount);

    summaryText.textContent = `Showing ${from}–${to} of ${result.totalCount}`;
    prevButton.disabled = !result.hasPrevious;
    nextButton.disabled = !result.hasNext;
}

prevButton.addEventListener("click", () => { state.page--; loadSales(); });
nextButton.addEventListener("click", () => { state.page++; loadSales(); });

pageSizeSelect.addEventListener("change", e => {
    state.pageSize = Number(e.target.value);
    state.page = 1;                          // go back to the first page
    loadSales();
});
```

### Behavior to handle

| Situation | Expected behavior |
|-----------|-------------------|
| The user **changes the page size** | Go back to **page 1** |
| The user **searches or filters** | Go back to **page 1** |
| A sale is **deleted or cancelled** | **Reload the current page** |
| The **last item of the last page** is removed | Move to the **previous page** |
| A **new sale is created** | Reload (the new sale is on page 1 when sorted by newest) |
| There are **no records** | Show "No sales found", and disable the pager |

---

## 5. Compatibility with the Dashboard

**Important:** the **Dashboard** also calls `GET /api/Sales`, and it expects the **full list** (an array) to calculate the **KPIs** and the **Weekly Sales chart**. If the endpoint now returns a **paged object**, the **Dashboard would break** or show **wrong totals** (only one page).

| Option | How it works |
|--------|--------------|
| **1. Keep the old behavior without paging parameters** (recommended) | `GET /api/Sales` returns the **full list**. Only a request **with `pageNumber` or `pageSize`** returns the **paged object** |
| **2. A separate endpoint** | Add `GET /api/Sales/paged` for the Sales page, and leave `GET /api/Sales` unchanged |
| **3. A summary endpoint for the dashboard** | The **dashboard** gets its totals from a dedicated endpoint (for example `GET /api/Dashboard/summary`), which calculates the sums **in the database** |

Option 3 is the **best long-term design**, because the dashboard then stops loading every sale. Whichever option is chosen, **retest the Dashboard** after the change.

---

## 6. Testing

### Test data: 57 sales, page size 10 (Illustrative)

| Test | Request | Expected result |
|------|---------|-----------------|
| First page | `pageNumber=1&pageSize=10` | 10 items, `hasPrevious = false`, `hasNext = true` |
| Middle page | `pageNumber=3&pageSize=10` | 10 items, both flags `true` |
| Last page | `pageNumber=6&pageSize=10` | **7 items**, `hasNext = false` |
| Total pages | any | `totalPages = 6`, `totalCount = 57` |
| Page beyond the last | `pageNumber=7&pageSize=10` | **Empty `items`** with the correct totals |
| Page number `0` or negative | `pageNumber=0` | Treated as page 1 (or `400 Bad Request`) |
| Page size `0` or negative | `pageSize=0` | Default or **minimum** size (or `400`) |
| Very large page size | `pageSize=100000` | **Limited to the maximum** (for example 100) |
| Different page sizes | `pageSize=25` | 3 pages (25, 25, 7) |
| **No duplicates** | Read every page in order | Every sale appears **exactly once** |
| **Sort order** | Page 1 | The **newest** sales first |
| Search | `search=INV-05` | Only matching sales, with a **filtered** `totalCount` |
| **Empty database** | any | `items = []`, `totalCount = 0`, `totalPages = 0` |

### Requests to try (Illustrative, in `Sales.http`)

```http
@baseUrl = https://localhost:7212/api

### First page
GET {{baseUrl}}/Sales?pageNumber=1&pageSize=10

### Last page
GET {{baseUrl}}/Sales?pageNumber=6&pageSize=10

### With search
GET {{baseUrl}}/Sales?pageNumber=1&pageSize=10&search=Rahim
```

### Frontend tests

| Test | Expected result |
|------|-----------------|
| The first page loads | 10 rows, **Previous** disabled |
| Click **Next** until the last page | **Next** is disabled on the last page |
| Change the **page size** | Back to page 1, with the new size |
| **Search** | Back to page 1, and the pager follows the results |
| **Delete or cancel** a sale | The list refreshes correctly |
| The **Dashboard** still shows the right totals | **Unchanged** |
| The **Invoice** modal still opens from the paged list | Works |

---

## 7. Verification Checklist

| Check | Result |
|-------|--------|
| The API returns **`items`, `pageNumber`, `pageSize`, `totalCount`, `totalPages`** | [ ] |
| `totalCount` and `totalPages` are **correct** | [ ] |
| The query is **sorted** with a unique tie-breaker | [ ] |
| **No record is repeated or missing** across pages | [ ] |
| **Invalid parameters** are handled | [ ] |
| The **maximum page size** is enforced | [ ] |
| The **Sales page** shows the pager and the summary text | [ ] |
| **Next / Previous** and the **page size** selector work | [ ] |
| **Search** resets to page 1 | [ ] |
| **Delete or cancel** refreshes the page correctly | [ ] |
| The **Dashboard** still works (KPIs and the chart) | [ ] |
| The **Liquid Glass** design is preserved | [ ] |

---

## Observations, Issues, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Debit and Credit, vouchers | [ ] |
| Trial Balance | [ ] |
| Sales pagination | [ ] |
| Problems | [ ] |

### Issues found

| # | System / page | Issue | Severity | Status |
|---|---------------|-------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

### Next steps

- [ ] **Farm Management:** test a **journal voucher with more than two lines**, and the **trial balance** after many vouchers
- [ ] **Farm Management:** check that the **Profit Report and Balance Sheet** agree with the trial balance
- [ ] **Sales:** retest the **Dashboard** after the pagination change
- [ ] **Sales:** consider the same **pagination** for **Products** and **Customers**
- [ ] **Sales:** add **sorting options** and **date filters** to the paged list

---

## Glossary

| Term | Meaning |
|------|---------|
| **Debit / Credit** | The **left** / **right** side of an account |
| **Double entry** | Every transaction has a **debit** and a **credit** of the same amount |
| **Journal Voucher** | A voucher for **adjustments, corrections, and non-cash** entries |
| **Contra Voucher** | A voucher for money moving **between cash and bank** |
| **Accrual** | An expense (or income) **recorded when it happens**, before the cash moves |
| **Trial Balance** | A list of all ledger balances, where **total debit = total credit** |
| **Pagination** | Returning a long list in **pages** |
| **Page size** | The number of records on **one page** |
| **Offset (Skip)** | The number of records to **skip** to reach the page |
| **Tie-breaker** | A unique field (like `Id`) added to the sort so that the order is **stable** |

---

## Summary

**Farm Management System: accounting**
- **Debit and credit** are the **left and right sides** of an account. **Assets and expenses** increase with debit. **Liabilities, equity, and income** increase with credit. Every transaction has **equal debit and credit**.
- A **Journal Voucher** records **non-cash** entries: **corrections** (a wrong entry is reversed, not deleted), **accruals**, **depreciation**, and **transfers between accounts**.
- A **Contra Voucher** moves money **between cash and bank**. It involves **only cash and bank accounts**, and the **total money does not change**.
- The **Trial Balance** lists every account's closing balance, and **total debit must equal total credit** (562,500 in the example). It finds **one-sided and arithmetic errors**, but **not** a wrong account, an omitted transaction, or errors that cancel out. It is the **starting point** of the **Profit Report** and the **Balance Sheet**.

**Sales Management System: pagination**
- **Pagination** returns the Sales list **one page at a time**: `GET /api/Sales?pageNumber=1&pageSize=10`, with `items`, `totalCount`, `totalPages`, `hasPrevious`, and `hasNext`.
- The backend **counts, sorts (with a unique tie-breaker), skips, and takes**: `Skip = (pageNumber − 1) × pageSize`. It **validates** the parameters and **limits** the page size.
- The frontend shows a **pager** (Previous, Next, page size, and "Showing x–y of z") and **resets to page 1** when the search or the page size changes.
- **Important:** the **Dashboard** also reads `/api/Sales`, so the endpoint must **stay compatible** (or the dashboard should get a **summary endpoint**), and the Dashboard must be **retested**.