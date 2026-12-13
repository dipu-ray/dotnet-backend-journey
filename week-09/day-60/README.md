# Farm Management System: Work Report

**Date:** 13 December 2026
**System:** Farm Management System

> **Note:** I do not have the screens or data of the system, so this report describes **what each module and page is for**, the **typical fields and rules**, and how the modules **connect**, and it has **fill-in spaces** (`[ ... ]`) for what was actually done and found. Examples and numbers are **illustrative**.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Work Done Today](#2-work-done-today)
- [3. Animals](#3-animals)
- [4. Production](#4-production)
- [5. Purchase](#5-purchase)
- [6. Cow & Qurbani](#6-cow--qurbani)
- [7. Account](#7-account)
- [8. Report Module](#8-report-module)
- [9. How the Modules Connect](#9-how-the-modules-connect)
- [10. Worked Example Across the Modules](#10-worked-example-across-the-modules)
- [11. Verification Checklist](#11-verification-checklist)
- [12. Observations, Issues, and Next Steps](#12-observations-issues-and-next-steps)
- [Glossary](#glossary)
- [Summary](#summary)

---

## 1. Overview

A **Farm Management System** records the daily work of a farm in one place: its **animals**, their **feed and production**, **purchases**, **animal sales** (including the **Qurbani** season), and the **accounts**.

**Modules covered today**

| # | Module | Pages / features |
|---|--------|------------------|
| 1 | **Animals** | Animal Setup, Animal Details, Feed Records, Animal Report, Semen Info |
| 2 | **Production** | Farm Production |
| 3 | **Purchase** | Item Purchase |
| 4 | **Cow & Qurbani** | Cow Sale, Sale List |
| 5 | **Account** | Received Voucher, Expense Voucher |
| 6 | **Report Module** | Ledger Summary |

```
Animals  ->  Production  ->  Cow & Qurbani (sales)  ->  Account (vouchers)  ->  Ledger Summary
              Purchase  ->  (feed and items, supplier payable)  ->  Account
```

---

## 2. Work Done Today

| # | Module | Page / feature | What was done | Status |
|---|--------|----------------|---------------|--------|
| 1 | Animals | **Animal Setup** | [ ] | [Done / Issue] |
| 2 | Animals | **Animal Details** | [ ] | [ ] |
| 3 | Animals | **Feed Records** | [ ] | [ ] |
| 4 | Animals | **Animal Report** | [ ] | [ ] |
| 5 | Animals | **Semen Info** | [ ] | [ ] |
| 6 | Production | **Farm Production** | [ ] | [ ] |
| 7 | Purchase | **Item Purchase** | [ ] | [ ] |
| 8 | Cow & Qurbani | **Cow Sale** | [ ] | [ ] |
| 9 | Cow & Qurbani | **Sale List** | [ ] | [ ] |
| 10 | Account | **Received Voucher** | [ ] | [ ] |
| 11 | Account | **Expense Voucher** | [ ] | [ ] |
| 12 | Report Module | **Ledger Summary** | [ ] | [ ] |

---

## 3. Animals

The Animals module keeps the **master data**, the **profile of every animal**, the **feeding**, and the **breeding information**.

### 3.1 Animal Setup

| Item | Details |
|------|---------|
| **Purpose** | Define the **basic lists** that the rest of the module uses |
| **Typical setup data** | **Animal types** (cow, goat, sheep, ...), **breeds**, **categories or groups** (calf, heifer, milking cow, bull), **sheds or pens**, and **status values** (active, sold, dead) |
| **Why it matters** | The **Animal Details** form uses these lists in its dropdowns, so they must exist first |
| What I set up | [ ] |

### 3.2 Animal Details

| Item | Details |
|------|---------|
| **Purpose** | The **profile of each animal** |
| **Typical fields** | **Tag or ID number**, type, **breed**, **gender**, **date of birth or age**, **weight**, color, **source** (born on the farm or purchased), purchase date and price, **shed or group**, **status**, and a photo |
| **Optional** | Parents (**sire and dam**), vaccination and health history |
| **Rules** | The **tag or ID must be unique**. The **status** changes when the animal is sold or dies |
| What I entered | [Number of animals, examples] |

### 3.3 Feed Records

| Item | Details |
|------|---------|
| **Purpose** | Record **what each animal or group is fed**, and the **cost** |
| **Typical fields** | **Date**, animal or group, **feed type**, **quantity and unit**, **cost**, feeding time, remarks |
| **Link to purchase** | The feed comes from the **purchased items** (stock), so using feed **reduces the stock** |
| **Use** | Find the **feed cost per animal or group**, which is the main cost of the farm |
| What I entered | [ ] |

### 3.4 Animal Report

| Item | Details |
|------|---------|
| **Purpose** | **Lists and summaries** of the animals |
| **Typical reports** | Animals by **type, breed, group, or status**, **age and weight** lists, **feed summary**, and **sold or active** counts |
| **Filters** | Type, status, shed, date range |
| **Output** | On screen, **print**, and **export** |
| What I checked | [The report matches the data entered: yes / no] |

### 3.5 Semen Info

| Item | Details |
|------|---------|
| **Purpose** | Keep the **semen (straw) records** used for **artificial insemination (AI)** |
| **Typical fields** | **Bull or sire name and ID**, breed, **semen batch or straw code**, **source or supplier**, **number of doses** (stock), **purchase date and cost** |
| **Usage** | Which **cow** was inseminated, **date**, **technician**, and the **result** (pregnancy check) |
| **Rule** | Using a dose **reduces the semen stock** |
| What I entered | [ ] |

---

## 4. Production

### 4.1 Farm Production

| Item | Details |
|------|---------|
| **Purpose** | Record what the farm **produces** |
| **Typical products** | **Milk** (litres), eggs, meat, crops, and by-products such as manure |
| **Typical fields** | **Date**, product, **animal or group** (where it applies), **quantity and unit**, session (morning or evening), quality notes, remarks |
| **Use** | Daily and monthly **production totals**, and the comparison of **production against feed cost** |
| **Link** | The production **adds to the stock** of the product, which is then **sold** or used |
| What I entered | [ ] |

---

## 5. Purchase

### 5.1 Item Purchase

| Item | Details |
|------|---------|
| **Purpose** | Record the **items bought** for the farm |
| **Typical items** | **Feed**, **medicine and vaccines**, **equipment**, supplies |
| **Typical fields** | **Supplier**, **date**, **items**, **quantity**, **unit price**, **total**, **paid amount**, and **due** |
| **Calculation** | `Quantity × Unit Price = Line Total`, and `Due = Total - Paid` |
| **Effects** | The **item stock increases**, and the **supplier payable** increases by the due amount |
| What I entered | [ ] |

**Example (Illustrative):** 20 bags of feed at 1,500 = **30,000**. Paid 20,000, so the **due is 10,000**, and the feed stock increases by 20 bags.

---

## 6. Cow & Qurbani

The **Qurbani** season (Eid-ul-Adha) is the busiest time for animal sales. This module handles the **sale of cows**, including **advance payments** and **delivery**.

### 6.1 Cow Sale

| Item | Details |
|------|---------|
| **Purpose** | Record the **sale of a cow** to a customer |
| **Typical fields** | **Customer** (name and phone), **animal** (tag, weight, breed), **sale price**, **advance or paid amount**, **due**, **sale date**, **delivery date**, payment method, notes |
| **Calculation** | `Due = Sale Price - Paid Amount` |
| **Effects** | The animal's **status** becomes **Sold** (or **Booked**), and the **income** is recorded in the accounts |
| **Rules** | A **sold animal cannot be sold again**. Payments **cannot exceed** the price |
| What I entered | [ ] |

### 6.2 Sale List

| Item | Details |
|------|---------|
| **Purpose** | The **list of all cow sales** |
| **Typical columns** | Sale number, **date**, customer, animal tag, **price**, **paid**, **due**, **delivery status** |
| **Filters** | Date range, customer, **status** (booked, delivered), paid or due |
| **Totals** | **Total sales**, **total received**, and **total due** |
| **Use** | Follow up the **dues** and the **deliveries**, and print the sale |
| What I checked | [ ] |

---

## 7. Account

The **vouchers** are the **records of money**: money coming in (**Received Voucher**) and money going out (**Expense Voucher**).

### 7.1 Received Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money received** (for example, payment for a cow sale) |
| **Typical fields** | **Voucher number**, **date**, **received from**, **account or head** (cow sales, other income, or a customer receivable), **amount**, **payment method** (cash, bank, mobile banking), reference, narration |
| **Accounting effect** | **Debit** Cash or Bank, **Credit** the income or the customer receivable |
| What I entered | [ ] |

### 7.2 Expense Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money paid out** (feed, medicine, salary, electricity, transport, and so on) |
| **Typical fields** | **Voucher number**, **date**, **paid to**, **expense head**, **amount**, **payment method**, reference, narration |
| **Accounting effect** | **Debit** the expense (or the supplier payable), **Credit** Cash or Bank |
| What I entered | [ ] |

| | Received Voucher | Expense Voucher |
|---|------------------|-----------------|
| **Money** | **In** | **Out** |
| **Debit** | Cash or Bank | Expense (or Supplier Payable) |
| **Credit** | Income or Customer Receivable | Cash or Bank |
| **Example** | Advance for a cow sale | Medicine bought in cash |

**Good practice:** every voucher has a **unique number**, a **date**, a **clear head**, and a **narration** that explains it. Mistakes are fixed with a **correction entry**, not by silent deletion.

---

## 8. Report Module

### 8.1 Ledger Summary

| Item | Details |
|------|---------|
| **Purpose** | A **summary of every account** for a period |
| **Columns** | Account, **opening balance**, **total debit**, **total credit**, **closing balance** |
| **Filters** | Date range, account group |
| **Check** | **Total debit equals total credit**, so the books are balanced |
| **Use** | See the **cash position**, **payables**, **receivables**, income, and expenses at a glance |
| What I checked | [ ] |

```
Closing Balance  =  Opening Balance  +  Debit  -  Credit       (for a debit-type account such as Cash)
Closing Balance  =  Opening Balance  +  Credit  -  Debit       (for a credit-type account such as Income or Payable)
```

---

## 9. How the Modules Connect

```
Animal Setup  ->  Animal Details  ->  Feed Records (feed cost)
                       │                    ▲
                       │                    └── uses feed from the stock bought in Item Purchase
                       ▼
                Farm Production  ->  production stock

Item Purchase  ->  stock increases  +  supplier payable
                                              │
Cow Sale  ->  animal status = Sold  +  income / customer due
      │                                       │
      ▼                                       ▼
 Sale List                      Received Voucher (money in)   Expense Voucher (money out)
                                              │                      │
                                              └─────────┬────────────┘
                                                        ▼
                                                 Ledger Summary
```

| From | To | Link |
|------|----|------|
| Animal Setup | Animal Details | The dropdown lists (type, breed, group) |
| Item Purchase | Feed Records | The feed stock that is used |
| Animal Details | Cow Sale | The animal being sold, and its status |
| Cow Sale | Received Voucher | The payments received for the sale |
| Item Purchase | Expense Voucher | The payments made to suppliers |
| Vouchers and sales | Ledger Summary | Every entry appears in the ledger |

---

## 10. Worked Example Across the Modules

> **Illustrative.** The numbers show how the modules connect. They are not data from the system.

| # | Event | Module | Effect |
|---|-------|--------|--------|
| 1 | Buy 20 bags of feed at 1,500 = **30,000**. Pay 20,000, due 10,000 | **Item Purchase** + **Expense Voucher** (20,000) | Feed stock +20 bags. Supplier payable 10,000 |
| 2 | Use 5 bags of feed for the cows (**7,500**) | **Feed Records** | Feed stock −5 bags. Feed cost 7,500 |
| 3 | Collect 120 litres of milk | **Farm Production** | Production recorded |
| 4 | Sell cow **C-101** for **150,000**. Advance 50,000 | **Cow Sale** + **Received Voucher** (50,000) | Animal status Sold. Customer due 100,000 |
| 5 | Receive the remaining 100,000 | **Received Voucher** | Customer due 0 |
| 6 | Pay 5,000 for medicine in cash | **Expense Voucher** | Medicine expense 5,000 |

### Resulting Ledger Summary (Illustrative)

Opening position: **Cash 200,000** (owner's capital 200,000).

| Account | Opening | Debit | Credit | Closing |
|---------|--------:|------:|-------:|--------:|
| Cash | 200,000 | 150,000 | 25,000 | **325,000 Dr** |
| Customer Receivable | 0 | 150,000 | 150,000 | 0 |
| Feed Stock | 0 | 30,000 | 7,500 | **22,500 Dr** |
| Feed Expense | 0 | 7,500 | 0 | **7,500 Dr** |
| Medicine Expense | 0 | 5,000 | 0 | **5,000 Dr** |
| Supplier Payable | 0 | 20,000 | 30,000 | **10,000 Cr** |
| Cow Sales Income | 0 | 0 | 150,000 | **150,000 Cr** |
| Owner's Capital | 200,000 Cr | 0 | 0 | **200,000 Cr** |
| **Total of the period** | | **362,500** | **362,500** | Balanced |

**Reading it**
- Cash: `200,000 + 150,000 received − 25,000 paid (20,000 to the supplier + 5,000 for medicine) = 325,000`.
- The debit and credit totals are equal (**362,500**), so the books balance.
- **Profit of the period (simple):** income `150,000` − expenses `7,500 + 5,000` = **`137,500`**.

---

## 11. Verification Checklist

| Check | Result |
|-------|--------|
| **Animal Setup** lists appear in the **Animal Details** dropdowns | [ ] |
| An animal's **tag is unique** (a duplicate is rejected) | [ ] |
| **Feed Records** reduce the **feed stock** | [ ] |
| **Semen Info** usage reduces the **semen stock** | [ ] |
| **Animal Report** matches the entered animals | [ ] |
| **Farm Production** totals are correct | [ ] |
| **Item Purchase**: total, paid, and due are calculated correctly | [ ] |
| **Item Purchase** increases the stock | [ ] |
| **Cow Sale**: due = price − paid | [ ] |
| A **sold animal** changes status and **cannot be sold again** | [ ] |
| **Sale List** totals (sales, received, due) are correct | [ ] |
| **Received Voucher** and **Expense Voucher** have unique numbers | [ ] |
| Voucher amounts appear in the **Ledger Summary** | [ ] |
| **Ledger Summary**: total debit equals total credit | [ ] |
| Invalid input (negative amount, letters, empty required fields) shows a **validation message** | [ ] |

---

## 12. Observations, Issues, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Animals | [ ] |
| Production and Purchase | [ ] |
| Cow & Qurbani | [ ] |
| Accounts and Ledger | [ ] |
| Good features | [ ] |
| Missing features | [ ] |

### Issues found

| # | Module / page | Issue | Severity | Status |
|---|---------------|-------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

### Questions to ask

- [ ] How does the **Cow Sale** connect to the **Received Voucher** (automatic or manual)?
- [ ] Are the **feed stock** and the **semen stock** reduced automatically?
- [ ] Can the **Ledger Summary** be filtered by account group, and exported?
- [ ] [Your question]

### Next steps

- [ ] Enter more data and test the **Qurbani season** flow (booking, advance, delivery, and the remaining payment)
- [ ] Compare the **Ledger Summary** with the vouchers by hand
- [ ] Test the **reports** with filters and date ranges
- [ ] Test the remaining modules of the system

---

## Glossary

| Term | Meaning |
|------|---------|
| **Qurbani** | The sacrifice of an animal during **Eid-ul-Adha**. Cow sales peak in this season |
| **AI (Artificial Insemination)** | Breeding a cow using **semen (a straw)** instead of a bull |
| **Sire / Dam** | The **father** / the **mother** of an animal |
| **Voucher** | A record of **one money transaction** (received or paid) |
| **Ledger** | The record of all entries of an **account** |
| **Ledger Summary** | The opening, debit, credit, and closing balance of every account |
| **Receivable / Payable** | Money **to be received** from customers / **to be paid** to suppliers |
| **Opening / Closing balance** | The balance at the **start** / **end** of the period |

---

## Summary

- Today's work covered **six modules** of the **Farm Management System**: **Animals** (setup, details, feed records, report, semen info), **Production**, **Purchase**, **Cow & Qurbani** (cow sale and sale list), **Account** (received and expense vouchers), and the **Ledger Summary** report.
- The modules are **connected**: the **animal master data** feeds the animal profiles, **purchases** supply the feed, **cow sales** change the animal status and create **income and dues**, the **vouchers** record the money, and the **Ledger Summary** shows the result.
- A correct system keeps **stock, animal status, vouchers, and the ledger in agreement**: feed use reduces the stock, a sold animal cannot be sold again, and the **total debit equals the total credit** in the ledger.
- The details of what was entered, found, and fixed are recorded in the `[ ... ]` spaces above.