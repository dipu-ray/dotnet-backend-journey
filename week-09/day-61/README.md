# Farm Management System: Dashboard, Invoices, and Reports Work Report

**Date:** 14 December 2026
**System:** Farm Management System

> **Note:** I do not have the screens or data of the system, so this report explains **what each feature is for**, the **typical fields, formulas, and rules**, and how the reports **fit together**. It has **fill-in spaces** (`[ ... ]` ) for what was actually done and found. All numbers and dates are **illustrative**, and continue the example of the previous day's report.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Work Done Today](#2-work-done-today)
- [3. Dashboard or Home](#3-dashboard-or-home)
- [4. Invoices](#4-invoices)
- [5. Report Module](#5-report-module)
- [6. Verification Checklist](#6-verification-checklist)
- [7. Observations, Issues, and Next Steps](#7-observations-issues-and-next-steps)
- [Glossary](#glossary)
- [Summary](#summary)

---

## 1. Overview

Today's work covered the **alerts on the dashboard**, the **milk invoices**, and the **financial reports** of the Farm Management System.

| # | Module | Features |
|---|--------|----------|
| 1 | **Dashboard or Home** | **Vaccination Due**, **Pregnancy / Delivery** |
| 2 | **Invoices** | **Milk production sell or invoice** |
| 3 | **Report Module** | **Cow Sales Report**, **Profit Report**, **Ledger Summary**, **Transaction**, **Cash Flow**, **Balance Sheet** |

```
Animal records (vaccines, breeding)  ->  Dashboard alerts
Milk production                      ->  Milk invoice  ->  Accounts (cash or receivable, income)
Sales, purchases, vouchers           ->  Ledger  ->  Reports (profit, cash flow, balance sheet)
```

---

## 2. Work Done Today

| # | Module | Feature | What was done | Status |
|---|--------|---------|---------------|--------|
| 1 | Dashboard | **Vaccination Due** | [ ] | [Done / Issue] |
| 2 | Dashboard | **Pregnancy / Delivery** | [ ] | [ ] |
| 3 | Invoices | **Milk production sell or invoice** | [ ] | [ ] |
| 4 | Reports | **Cow Sales Report** | [ ] | [ ] |
| 5 | Reports | **Profit Report** | [ ] | [ ] |
| 6 | Reports | **Ledger Summary** | [ ] | [ ] |
| 7 | Reports | **Transaction** | [ ] | [ ] |
| 8 | Reports | **Cash Flow** | [ ] | [ ] |
| 9 | Reports | **Balance Sheet** | [ ] | [ ] |

---

## 3. Dashboard or Home

The dashboard gives the farm manager the **things that need attention today**, so that **no vaccination or delivery is missed**.

### 3.1 Vaccination Due

| Item | Details |
|------|---------|
| **Purpose** | Show the animals whose **vaccination is due or overdue** |
| **Typical data** | **Animal tag**, **vaccine name**, **last vaccination date**, **interval** (for example every 6 or 12 months), **next due date**, status |
| **Rule** | `Next Due Date = Last Vaccination Date + Interval` |
| **Statuses** | **Overdue** (the due date has passed), **Due today**, **Upcoming** (within the next 7 or 30 days) |
| **Display** | A **count** on the dashboard, and a **list** sorted by the **most urgent first**, with a link to the animal |
| **After vaccination** | Recording the new vaccination date **moves the next due date forward**, and the animal **leaves the due list** |
| What I checked | [ ] |

**Example (Illustrative, today is 14 December 2026; vaccine names are examples)**

| Animal | Vaccine | Last given | Interval | Next due | Status |
|--------|---------|------------|----------|----------|--------|
| C-102 | FMD | 10 Jun 2026 | 6 months | 10 Dec 2026 | **Overdue** (4 days) |
| C-103 | FMD | 14 Jun 2026 | 6 months | 14 Dec 2026 | **Due today** |
| C-104 | Anthrax | 5 Jan 2026 | 12 months | 5 Jan 2027 | **Upcoming** (22 days) |

### 3.2 Pregnancy / Delivery

| Item | Details |
|------|---------|
| **Purpose** | Track the **pregnant animals** and the **expected deliveries** (calving) |
| **Typical data** | **Animal tag**, **breeding or AI date** (and the semen or bull used), **pregnancy check date and result**, **expected delivery date**, **actual delivery date**, **calf details** |
| **Rule** | `Expected Delivery Date = Breeding Date + Gestation Period` (about **283 days** for a cow; the system's setting may differ) |
| **Statuses** | **Pregnant (confirmed)**, **Delivery soon** (for example within 30 days), **Overdue** (the expected date has passed), **Delivered** |
| **Display** | A **count** and a **list** on the dashboard, with the **days remaining** |
| **After delivery** | Record the **delivery date** and the **calf** (tag, sex, weight). A **new animal record** can be created for the calf |
| **Link** | The breeding date comes from the **AI and Semen Info** records |
| What I checked | [ ] |

**Example (Illustrative, today is 14 December 2026)**

| Animal | Breeding date | Expected delivery (+283 days) | Status |
|--------|---------------|-------------------------------|--------|
| C-105 | 10 Mar 2026 | **18 Dec 2026** | **Delivery soon** (4 days) |
| C-106 | 20 Feb 2026 | **30 Nov 2026** | **Overdue** (14 days): check the animal |
| C-107 | 15 May 2026 | 22 Feb 2027 | Pregnant (not yet due) |

> The dashboard alerts depend on the **dates entered** in the animal records. Missing or wrong dates give **missing or wrong alerts**.

---

## 4. Invoices

### 4.1 Milk Production Sell or Invoice

| Item | Details |
|------|---------|
| **Purpose** | Sell the **milk produced on the farm**, and give the buyer an **invoice** |
| **Typical fields** | **Invoice number**, **date**, **customer**, **quantity (litres)**, **rate per litre**, **amount**, **paid amount**, **due**, payment method, notes |
| **Calculation** | `Amount = Litres × Rate`, and `Due = Amount - Paid` |
| **Source** | The milk comes from the **Farm Production** records |
| **Stock check** | `Available Milk = Produced - Already Sold (- Used)`. **A sale cannot be more than the available milk** |
| **Accounting effect** | **Debit** Cash (if paid) or the Customer Receivable (if due), **Credit** Milk Sales Income |
| **Output** | View and **print** the invoice |
| What I tested | [ ] |

**Example (Illustrative)**

| Invoice | Customer | Litres | Rate | Amount | Paid | Due |
|---------|----------|-------:|-----:|-------:|-----:|----:|
| INV-M-001 | Customer A | 100 | 60 | 6,000 | 6,000 | 0 |
| INV-M-002 | Customer B | 50 | 60 | 3,000 | 0 | 3,000 |

| Step | Event | Milk available |
|------|-------|---------------:|
| 1 | Production of the day | 150 L |
| 2 | INV-M-001 sells 100 L | 50 L |
| 3 | INV-M-002 sells 50 L | 0 L |
| 4 | A sale of 10 L more | **Rejected** (nothing available) |

**Accounting entries (Illustrative)**

| Invoice | Debit | Credit | Amount |
|---------|-------|--------|-------:|
| INV-M-001 | Cash | Milk Sales Income | 6,000 |
| INV-M-002 | Customer Receivable | Milk Sales Income | 3,000 |

The due amount of **INV-M-002** stays as a **receivable** until the customer pays (a **Received Voucher**).

---

## 5. Report Module

The reports show the **financial picture of the farm**. They all come from the **same records** (sales, purchases, vouchers, and invoices), so they **must agree with each other**.

### The data used for the report examples (Illustrative)

This example **continues the previous day** (the numbers of 13 December) and adds the **milk invoices** of today.

**Opening position:** Cash **200,000**, and Owner's Capital **200,000**.

| # | Date | Event | Debit | Credit | Amount |
|---|------|-------|-------|--------|-------:|
| 1 | 13 Dec | Feed purchase | Feed Stock | Supplier Payable | 30,000 |
| 2 | 13 Dec | Payment to the supplier | Supplier Payable | Cash | 20,000 |
| 3 | 13 Dec | Feed used for the cows | Feed Expense | Feed Stock | 7,500 |
| 4 | 13 Dec | Cow sale (cow C-101) | Customer Receivable | Cow Sales Income | 150,000 |
| 5 | 13 Dec | Money received for the cow (50,000 advance + 100,000) | Cash | Customer Receivable | 150,000 |
| 6 | 13 Dec | Medicine bought in cash | Medicine Expense | Cash | 5,000 |
| 7 | 14 Dec | Milk invoice INV-M-001 (paid) | Cash | Milk Sales Income | 6,000 |
| 8 | 14 Dec | Milk invoice INV-M-002 (due) | Customer Receivable | Milk Sales Income | 3,000 |

### 5.1 Cow Sales Report

| Item | Details |
|------|---------|
| **Purpose** | The **sales of cows** in a period, with the **money received and due** |
| **Typical columns** | **Sale number, date, customer, animal tag, price, received, due, delivery status** |
| **Filters** | Date range, customer, **paid or due** |
| **Totals** | **Number of cows sold**, **total sales**, **total received**, **total due** |
| **Use** | See the **Qurbani season** result and follow up the **dues** |
| What I checked | [ ] |

| Sale | Date | Customer | Animal | Price | Received | Due |
|------|------|----------|--------|------:|---------:|----:|
| [Sale no.] | 13 Dec 2026 | [Customer] | C-101 | 150,000 | 150,000 | 0 |
| **Total** | | | **1 cow** | **150,000** | **150,000** | **0** |

### 5.2 Profit Report

| Item | Details |
|------|---------|
| **Purpose** | Show whether the farm **made a profit or a loss** in a period |
| **Formula** | `Profit = Total Income - Total Expenses` |
| **Contents** | **Income by head** (cow sales, milk sales, other) and **expenses by head** (feed, medicine, salary, and so on) |
| **Filters** | Date range |
| What I checked | [ ] |

| Head | Amount |
|------|-------:|
| Cow Sales Income | 150,000 |
| Milk Sales Income | 9,000 |
| **Total income** | **159,000** |
| Feed Expense | 7,500 |
| Medicine Expense | 5,000 |
| **Total expenses** | **12,500** |
| **Net profit** | **146,500** |

> This **simple profit** does **not** include the **cost of the animal** that was sold, or the rearing cost over the years. A **more accurate profit** subtracts those too. The report's **definition of profit** should be confirmed.

### 5.3 Ledger Summary

| Item | Details |
|------|---------|
| **Purpose** | The **opening, debit, credit, and closing** balance of **every account** |
| **Check** | **Total debit equals total credit** |
| What I checked | [ ] |

| Account | Opening | Debit | Credit | Closing |
|---------|--------:|------:|-------:|--------:|
| Cash | 200,000 | 156,000 | 25,000 | **331,000 Dr** |
| Customer Receivable | 0 | 153,000 | 150,000 | **3,000 Dr** |
| Feed Stock | 0 | 30,000 | 7,500 | **22,500 Dr** |
| Feed Expense | 0 | 7,500 | 0 | **7,500 Dr** |
| Medicine Expense | 0 | 5,000 | 0 | **5,000 Dr** |
| Supplier Payable | 0 | 20,000 | 30,000 | **10,000 Cr** |
| Cow Sales Income | 0 | 0 | 150,000 | **150,000 Cr** |
| Milk Sales Income | 0 | 0 | 9,000 | **9,000 Cr** |
| Owner's Capital | 200,000 Cr | 0 | 0 | **200,000 Cr** |
| **Total of the period** | | **371,500** | **371,500** | Balanced |

### 5.4 Transaction

| Item | Details |
|------|---------|
| **Purpose** | The **detailed list of every transaction** in a period, in date order |
| **Typical columns** | **Date, voucher or invoice number, type, account (or head), description, debit, credit** |
| **Filters** | Date range, **type** (received, expense, sale, purchase, invoice), account |
| **Use** | **Trace any figure** of the other reports **back to its transactions** (drill-down) |
| What I checked | [ ] |

| # | Date | Type | Description | Debit | Credit | Amount |
|---|------|------|-------------|-------|--------|-------:|
| 1 | 13 Dec | Purchase | Feed purchase | Feed Stock | Supplier Payable | 30,000 |
| 2 | 13 Dec | Expense Voucher | Payment to the supplier | Supplier Payable | Cash | 20,000 |
| 3 | 13 Dec | Feed record | Feed used | Feed Expense | Feed Stock | 7,500 |
| 4 | 13 Dec | Cow sale | Cow C-101 | Customer Receivable | Cow Sales Income | 150,000 |
| 5 | 13 Dec | Received Voucher | Money for the cow sale | Cash | Customer Receivable | 150,000 |
| 6 | 13 Dec | Expense Voucher | Medicine | Medicine Expense | Cash | 5,000 |
| 7 | 14 Dec | Milk invoice | INV-M-001 | Cash | Milk Sales Income | 6,000 |
| 8 | 14 Dec | Milk invoice | INV-M-002 | Customer Receivable | Milk Sales Income | 3,000 |

### 5.5 Cash Flow

| Item | Details |
|------|---------|
| **Purpose** | Show the **cash that came in and went out** in a period, and the **change in cash** |
| **Formula** | `Closing Cash = Opening Cash + Cash In - Cash Out` |
| **Difference from profit** | Profit counts **income and expenses when they happen**. Cash flow counts **only real cash** movements |
| What I checked | [ ] |

| Item | Amount |
|------|-------:|
| **Opening cash** | 200,000 |
| Cash in: money received for the cow sale | 150,000 |
| Cash in: milk sold for cash (INV-M-001) | 6,000 |
| **Total cash in** | **156,000** |
| Cash out: payment to the supplier | 20,000 |
| Cash out: medicine | 5,000 |
| **Total cash out** | **25,000** |
| **Net cash flow** | **131,000** |
| **Closing cash** | **331,000** |

**Why the profit (146,500) is different from the net cash flow (131,000)**

| Item | Amount |
|------|-------:|
| Net profit | 146,500 |
| Less: **milk still due** from the customer (not yet cash) | −3,000 |
| Less: **feed stock** bought but not yet used | −22,500 |
| Add: **supplier payable** not yet paid | +10,000 |
| **Net cash flow** | **131,000** |

### 5.6 Balance Sheet

| Item | Details |
|------|---------|
| **Purpose** | What the farm **owns, owes, and is worth** on **one date** |
| **Formula** | `Assets = Liabilities + Equity` |
| **Parts** | **Assets** (cash, receivables, stock, animals, equipment), **Liabilities** (payables, loans), **Equity** (owner's capital plus profit) |
| What I checked | [ ] |

**Balance Sheet as at 14 December 2026 (Illustrative)**

| Assets | Amount | Liabilities and Equity | Amount |
|--------|-------:|------------------------|-------:|
| Cash | 331,000 | **Liabilities** | |
| Customer Receivable | 3,000 | Supplier Payable | 10,000 |
| Feed Stock | 22,500 | **Equity** | |
| | | Owner's Capital | 200,000 |
| | | Profit of the period | 146,500 |
| **Total assets** | **356,500** | **Total liabilities and equity** | **356,500** |

> A real farm balance sheet also lists the **animals (livestock)**, **equipment**, and **land**. The example is **simplified**.

### 5.7 How the reports agree with each other

| Check | Example |
|-------|---------|
| The **ledger** debit total equals the credit total | `371,500 = 371,500` |
| **Cow sales** in the Cow Sales Report equal the **Cow Sales Income** in the ledger and the profit report | `150,000` everywhere |
| **Milk invoices** equal the **Milk Sales Income** | `6,000 + 3,000 = 9,000` |
| **Profit** in the profit report equals the **profit in the balance sheet** | `146,500` |
| **Closing cash** in the cash flow equals **Cash** in the ledger and in the balance sheet | `331,000` |
| **Assets** equal **liabilities plus equity** | `356,500 = 356,500` |

```
Transactions  ->  Ledger Summary  ->  Profit Report
                        │                  │
                        ├──> Cash Flow     └──> Balance Sheet (equity)
                        └──> Balance Sheet (assets and liabilities)
```

---

## 6. Verification Checklist

| Check | Result |
|-------|--------|
| **Vaccination Due:** the next due date = last date + interval | [ ] |
| **Vaccination Due:** **overdue**, **due today**, and **upcoming** animals are shown correctly | [ ] |
| **Vaccination Due:** after a new vaccination, the animal **leaves the list** | [ ] |
| **Pregnancy / Delivery:** the expected date = breeding date + gestation | [ ] |
| **Pregnancy / Delivery:** **delivery soon** and **overdue** are shown correctly | [ ] |
| **Pregnancy / Delivery:** recording the delivery **updates the status** (and the calf is recorded) | [ ] |
| **Milk invoice:** amount = litres × rate, due = amount − paid | [ ] |
| **Milk invoice:** a sale **above the available milk** is rejected | [ ] |
| **Milk invoice:** the **cash or receivable** and the **income** appear in the ledger | [ ] |
| **Cow Sales Report** totals match the **Sale List** | [ ] |
| **Profit Report:** profit = income − expenses | [ ] |
| **Ledger Summary:** total debit = total credit | [ ] |
| **Transaction** list matches the vouchers, sales, and invoices | [ ] |
| **Cash Flow:** closing cash = opening cash + in − out | [ ] |
| **Balance Sheet:** assets = liabilities + equity | [ ] |
| The **reports agree with each other** (see section 5.7) | [ ] |
| **Date range filters** work in every report | [ ] |

---

## 7. Observations, Issues, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Dashboard alerts | [ ] |
| Milk invoices | [ ] |
| Reports and their agreement | [ ] |
| Good features | [ ] |
| Missing features | [ ] |

### Issues found

| # | Module / page | Issue | Severity | Status |
|---|---------------|-------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

### Questions to ask

- [ ] How is the **profit** defined in the Profit Report (is the **cost of the animal** included)?
- [ ] Is the **gestation period** and the **vaccination interval** configurable?
- [ ] Does the **milk invoice** reduce the **milk stock** automatically?
- [ ] Does the **Balance Sheet** include the **animals** (livestock) and the **equipment**?
- [ ] [Your question]

### Next steps

- [ ] Test the reports with **more data** and with **different date ranges**
- [ ] Check that **every report agrees** with the ledger
- [ ] Test the **dashboard alerts** with animals in each status
- [ ] Test the **remaining modules** of the system

---

## Glossary

| Term | Meaning |
|------|---------|
| **Vaccination due** | A vaccination that is **due soon or overdue** for an animal |
| **Gestation period** | The **length of the pregnancy** (about 283 days for a cow) |
| **Calving / Delivery** | The **birth of a calf** |
| **Cash Flow** | The **real cash** that came in and went out |
| **Profit** | **Income minus expenses** of a period |
| **Balance Sheet** | What the business **owns (assets)**, **owes (liabilities)**, and the **owner's share (equity)** on one date |
| **Ledger Summary** | The opening, debit, credit, and closing balance of every account |
| **Receivable / Payable** | Money **to be received** / **to be paid** |

---

## Summary

- The **dashboard** brings the urgent animal care to the front: **Vaccination Due** (next due = last date + interval) and **Pregnancy / Delivery** (expected delivery = breeding date + about 283 days), each with **overdue, due, and upcoming** states.
- The **milk invoice** sells the milk from **Farm Production**: `Amount = Litres × Rate`, a sale cannot exceed the **available milk**, and the entry goes to **Cash or Receivable** and **Milk Sales Income**.
- The **six reports** come from the **same transactions**: the **Cow Sales Report** (sales and dues), the **Profit Report** (income − expenses), the **Ledger Summary** (opening, debit, credit, closing), the **Transaction** list (the detail behind every figure), the **Cash Flow** (real cash in and out), and the **Balance Sheet** (assets = liabilities + equity).
- A correct system makes the **reports agree**: the ledger balances, the **closing cash** is the same in the ledger, the cash flow, and the balance sheet, and the **profit** appears in the **equity**.