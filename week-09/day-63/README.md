# Work Report: Farm Management Accounting and Sales Module Pagination

**Date:** 17 December 2026

Today's work:

1. **Farm Management System:** **Debit and Credit**, **Journal Voucher and Contra Voucher**, and the **Trial Balance**
2. **Sales Management System:** Adding **pagination** to the **Sales module**

> **Note:** I do not have the screens or the source code, so Part 1 explains the **accounting concepts and how they work in the system**, and Part 2 explains the **pagination design** with **illustrative code**.

## Table of Contents
- [1. Work Done Today](#1-work-done-today)
- [Part 1: Farm Management System: Accounting](#part-1-farm-management-system-accounting)
  - [1. Debit and Credit](#1-debit-and-credit)
  - [2. Journal Voucher and Contra Voucher](#2-journal-voucher-and-contra-voucher)
  - [3. Trial Balance](#3-trial-balance)
- [Part 2: Sales Management System: Pagination](#part-2-sales-management-system-pagination)
  - [1. Why Pagination](#1-why-pagination)
  - [2. API Design](#2-api-design)
  - [3. Backend Implementation](#3-backend-implementation)
  - [4. Frontend Integration](#4-frontend-integration)
  - [5. Compatibility with the Dashboard](#5-compatibility-with-the-dashboard)
  - [6. Testing](#6-testing)
- [Summary](#summary)

---

## 1. Work Done Today

| # | System | Topic |
|---|--------|-------|
| 1 | Farm Management | **Debit and Credit** |
| 2 | Farm Management | **Journal Voucher** |
| 3 | Farm Management | **Contra Voucher** |
| 4 | Farm Management | **Trial Balance** |
| 5 | Sales Management | **Pagination in the Sales module** |

---

# Part 1: Farm Management System: Accounting

## 1. Debit and Credit

| Term | Meaning |
|------|---------|
| **Debit (Dr)** | The **left** side of an account |
| **Credit (Cr)** | The **right** side of an account |

### The effect by account type

| Account type | Farm examples | Increases with | Decreases with |
|--------------|---------------|----------------|----------------|
| **Asset** | Cash, Bank, Customer Receivable, Feed Stock, Animals, Equipment | **Debit** | Credit |
| **Expense** | Feed, Medicine, Wages, Utilities | **Debit** | Credit |
| **Liability** | Supplier Payable, Customer Advances, Accrued Expenses | **Credit** | Debit |
| **Equity** | Owner's Capital | **Credit** | Debit |
| **Income** | Cow Sales, Milk Sales | **Credit** | Debit |

---

## 2. Journal Voucher and Contra Voucher

A **voucher** records **one transaction**. Four types are used in the accounts.

| Voucher | Money | Used for |
|---------|-------|----------|
| **Received Voucher** | **In** (cash or bank) | Money received |
| **Expense (Payment) Voucher** | **Out** (cash or bank) | Money paid |
| **Journal Voucher** | **No cash or bank** movement | **Adjustments, corrections, and non-cash transactions** |
| **Contra Voucher** | **Between cash and bank** | Moving money between the farm's **own cash and bank accounts** |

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

### How it is prepared

```
1. Take the closing balance of every ledger account
2. Put debit balances in the Debit column, credit balances in the Credit column
3. Add each column
4. Compare the two totals
```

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