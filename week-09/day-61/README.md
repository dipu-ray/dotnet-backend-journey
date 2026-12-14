# Farm Management System: Dashboard, Invoices, and Reports Work Report

**Date:** 14 December 2026  
**System:** Farm Management System

> **Note:** I do not have the screens or data of the system, so this report explains **what each feature is for**, the **typical fields, formulas, and rules**, and how the reports **fit together**.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Dashboard or Home](#2-dashboard-or-home)
- [3. Invoices](#3-invoices)
- [4. Report Module](#4-report-module)
- [Summary](#summary)

---

## 1. Overview

| # | Module | Features |
|---|--------|----------|
| 1 | **Dashboard or Home** | **Vaccination Due**, **Pregnancy / Delivery** |
| 2 | **Invoices** | **Milk production sell or invoice** |
| 3 | **Report Module** | **Cow Sales Report**, **Profit Report**, **Ledger Summary**, **Transaction**, **Cash Flow**, **Balance Sheet** |

---

## 2. Dashboard or Home

### 2.1 Vaccination Due

| Item | Details |
|------|---------|
| **Purpose** | Show the animals whose **vaccination is due or overdue** |
| **Typical data** | **Animal tag**, **vaccine name**, **last vaccination date**, **interval** (for example every 6 or 12 months), **next due date**, status |
| **Rule** | `Next Due Date = Last Vaccination Date + Interval` |
| **Statuses** | **Overdue** (the due date has passed), **Due today**, **Upcoming** (within the next 7 or 30 days) |
| **Display** | A **count** on the dashboard, and a **list** sorted by the **most urgent first**, with a link to the animal |
| **After vaccination** | Recording the new vaccination date **moves the next due date forward**, and the animal **leaves the due list** |

### 2.2 Pregnancy / Delivery

| Item | Details |
|------|---------|
| **Purpose** | Track the **pregnant animals** and the **expected deliveries** (calving) |
| **Typical data** | **Animal tag**, **breeding or AI date** (and the semen or bull used), **pregnancy check date and result**, **expected delivery date**, **actual delivery date**, **calf details** |
| **Rule** | `Expected Delivery Date = Breeding Date + Gestation Period` (about **283 days** for a cow; the system's setting may differ) |
| **Statuses** | **Pregnant (confirmed)**, **Delivery soon** (for example within 30 days), **Overdue** (the expected date has passed), **Delivered** |
| **Display** | A **count** and a **list** on the dashboard, with the **days remaining** |
| **After delivery** | Record the **delivery date** and the **calf** (tag, sex, weight). A **new animal record** can be created for the calf |
| **Link** | The breeding date comes from the **AI and Semen Info** records |

---

## 3. Invoices

### 3.1 Milk Production Sell or Invoice

| Item | Details |
|------|---------|
| **Purpose** | Sell the **milk produced on the farm**, and give the buyer an **invoice** |
| **Typical fields** | **Invoice number**, **date**, **customer**, **quantity (litres)**, **rate per litre**, **amount**, **paid amount**, **due**, payment method, notes |
| **Calculation** | `Amount = Litres × Rate`, and `Due = Amount - Paid` |
| **Source** | The milk comes from the **Farm Production** records |
| **Stock check** | `Available Milk = Produced - Already Sold (- Used)`. **A sale cannot be more than the available milk** |
| **Accounting effect** | **Debit** Cash (if paid) or the Customer Receivable (if due), **Credit** Milk Sales Income |
| **Output** | View and **print** the invoice |

---

## 4. Report Module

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

### 4.1 Cow Sales Report

| Item | Details |
|------|---------|
| **Purpose** | The **sales of cows** in a period, with the **money received and due** |
| **Typical columns** | **Sale number, date, customer, animal tag, price, received, due, delivery status** |
| **Filters** | Date range, customer, **paid or due** |
| **Totals** | **Number of cows sold**, **total sales**, **total received**, **total due** |
| **Use** | See the **Qurbani season** result and follow up the **dues** |

| Sale | Date | Customer | Animal | Price | Received | Due |
|------|------|----------|--------|------:|---------:|----:|
| [Sale no.] | 13 Dec 2026 | [Customer] | C-101 | 150,000 | 150,000 | 0 |
| **Total** | | | **1 cow** | **150,000** | **150,000** | **0** |

### 4.2 Profit Report

| Item | Details |
|------|---------|
| **Purpose** | Show whether the farm **made a profit or a loss** in a period |
| **Formula** | `Profit = Total Income - Total Expenses` |
| **Contents** | **Income by head** (cow sales, milk sales, other) and **expenses by head** (feed, medicine, salary, and so on) |
| **Filters** | Date range |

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

### 4.3 Ledger Summary

| Item | Details |
|------|---------|
| **Purpose** | The **opening, debit, credit, and closing** balance of **every account** |
| **Check** | **Total debit equals total credit** |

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

### 4.4 Transaction

| Item | Details |
|------|---------|
| **Purpose** | The **detailed list of every transaction** in a period, in date order |
| **Typical columns** | **Date, voucher or invoice number, type, account (or head), description, debit, credit** |
| **Filters** | Date range, **type** (received, expense, sale, purchase, invoice), account |
| **Use** | **Trace any figure** of the other reports **back to its transactions** (drill-down) |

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

### 4.5 Cash Flow

| Item | Details |
|------|---------|
| **Purpose** | Show the **cash that came in and went out** in a period, and the **change in cash** |
| **Formula** | `Closing Cash = Opening Cash + Cash In - Cash Out` |
| **Difference from profit** | Profit counts **income and expenses when they happen**. Cash flow counts **only real cash** movements |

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

### 4.6 Balance Sheet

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

---

## Summary

- The **dashboard** brings the urgent animal care to the front: **Vaccination Due** (next due = last date + interval) and **Pregnancy / Delivery** (expected delivery = breeding date + about 283 days), each with **overdue, due, and upcoming** states.
- The **milk invoice** sells the milk from **Farm Production**: `Amount = Litres × Rate`, a sale cannot exceed the **available milk**, and the entry goes to **Cash or Receivable** and **Milk Sales Income**.
- The **six reports** come from the **same transactions**: the **Cow Sales Report** (sales and dues), the **Profit Report** (income − expenses), the **Ledger Summary** (opening, debit, credit, closing), the **Transaction** list (the detail behind every figure), the **Cash Flow** (real cash in and out), and the **Balance Sheet** (assets = liabilities + equity).
- A correct system makes the **reports agree**: the ledger balances, the **closing cash** is the same in the ledger, the cash flow, and the balance sheet, and the **profit** appears in the **equity**.