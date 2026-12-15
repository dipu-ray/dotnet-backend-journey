# Farm Management System: Purchase, Delivery, Cow & Qurbani, and Accounts Work Report

**Date:** 15 December 2026
**System:** Farm Management System

> **Note:** I do not have the screens or data of the system, so this report explains **what each area is for**, the **typical fields, formulas, and rules**, and how the areas **connect**. It has **fill-in spaces** (`[ ... ]`) for what was actually done and found. All numbers are **illustrative**, and continue the example of the previous two reports (closing position of 14 December).

## Table of Contents
- [1. Overview](#1-overview)
- [2. Work Done Today](#2-work-done-today)
- [3. The Day's Example Data](#3-the-days-example-data)
- [4. Purchase & Inventory](#4-purchase--inventory)
- [5. Delivery & Return / Client Due](#5-delivery--return--client-due)
- [6. Cow & Qurbani](#6-cow--qurbani)
- [7. Account & Voucher](#7-account--voucher)
- [8. Verification Checklist](#8-verification-checklist)
- [9. Observations, Issues, and Next Steps](#9-observations-issues-and-next-steps)
- [Glossary](#glossary)
- [Summary](#summary)

---

## 1. Overview

Today's work covered four areas of the **Farm Management System**.

| # | Area | What it covers |
|---|------|----------------|
| 1 | **Purchase & Inventory** | Buying items, and keeping track of the **stock** (in, out, adjustment, and low stock) |
| 2 | **Delivery & Return / Client Due** | **Delivering** goods and animals, handling **returns**, and following up the **money clients still owe** |
| 3 | **Cow & Qurbani** | **Booking and selling cows**, especially for the **Qurbani** season, with advance payments |
| 4 | **Account & Voucher** | Recording **money in and out** with **vouchers**, and seeing the result in the ledger |

```
Purchase  ->  Inventory (stock)  ->  used on the farm (feed expense)
                                         
Cow & Qurbani (booking, sale)  ->  Delivery  ->  Return (if any)  ->  Client Due
                                                                          │
Account & Voucher (received and expense vouchers)  <────────────────────┘
        │
        ▼
     Ledger (stock, receivables, payables, income, expense)
```

---

## 2. Work Done Today

| # | Area | Feature | What was done | Status |
|---|------|---------|---------------|--------|
| 1 | Purchase & Inventory | **Purchase** (items) | [ ] | [Done / Issue] |
| 2 | Purchase & Inventory | **Inventory** (stock in and out, adjustment, low stock) | [ ] | [ ] |
| 3 | Delivery & Return / Client Due | **Delivery** | [ ] | [ ] |
| 4 | Delivery & Return / Client Due | **Return** | [ ] | [ ] |
| 5 | Delivery & Return / Client Due | **Client Due** | [ ] | [ ] |
| 6 | Cow & Qurbani | **Booking** and **Cow Sale** | [ ] | [ ] |
| 7 | Cow & Qurbani | **Sale List** | [ ] | [ ] |
| 8 | Account & Voucher | **Received Voucher** | [ ] | [ ] |
| 9 | Account & Voucher | **Expense Voucher** | [ ] | [ ] |

---

## 3. The Day's Example Data

> **Illustrative.** These events are used in the examples of every section below.

**Opening position (the closing of 14 December)**

| Account | Balance |
|---------|--------:|
| Cash | 331,000 Dr |
| Customer Receivable (Customer B, milk invoice) | 3,000 Dr |
| Feed Stock (15 bags at 1,500) | 22,500 Dr |
| Feed Expense | 7,500 Dr |
| Medicine Expense | 5,000 Dr |
| Supplier Payable | 10,000 Cr |
| Cow Sales Income | 150,000 Cr |
| Milk Sales Income | 9,000 Cr |
| Owner's Capital | 200,000 Cr |

**Events of 15 December**

| # | Event | Debit | Credit | Amount |
|---|-------|-------|--------|-------:|
| 1 | **Purchase** of 10 bags of feed at 1,500 (**15,000**). Paid 5,000, due 10,000 | Feed Stock | Cash 5,000 and Supplier Payable 10,000 | 15,000 |
| 2 | **Feed used** by the cows: 4 bags (**6,000**) | Feed Expense | Feed Stock | 6,000 |
| 3 | **Stock adjustment**: 1 damaged bag (**1,500**) | Stock Loss | Feed Stock | 1,500 |
| 4 | **Cow sale** C-103 to **Customer E** for **120,000**. Received 70,000, due 50,000 | Cash 70,000 and Customer Receivable 50,000 | Cow Sales Income | 120,000 |
| 5 | **Booking** of cow C-102 by **Customer D**, price 180,000. **Advance 60,000** received | Cash | Customer Advances | 60,000 |
| 6 | **Milk return**: Customer B returns 5 litres (spoiled) at 60 = **300** | Milk Sales Return | Customer Receivable | 300 |
| 7 | **Client due collection**: Customer B pays **1,000** | Cash | Customer Receivable | 1,000 |
| 8 | **Wages** paid in cash | Wages Expense | Cash | 8,000 |

---

## 4. Purchase & Inventory

### 4.1 Purchase (Item Purchase)

| Item | Details |
|------|---------|
| **Purpose** | Record the **items bought** (feed, medicine, equipment, supplies) from a supplier |
| **Typical fields** | **Supplier**, **date**, **items**, **quantity**, **unit price**, **total**, **paid amount**, **due** |
| **Calculation** | `Line Total = Quantity × Unit Price`, and `Due = Total - Paid` |
| **Effects** | The **stock increases**, and the **supplier payable** increases by the due amount |
| What I did | [ ] |

**Example (event 1):** 10 bags × 1,500 = **15,000**. Paid **5,000**, so the **due is 10,000**. The feed stock rises by **10 bags**, and the **supplier payable** rises by **10,000** (from 10,000 to **20,000**).

### 4.2 Inventory

| Item | Details |
|------|---------|
| **Purpose** | Know **how much of each item is in stock**, and **what it is worth** |
| **Stock in** | **Purchases** (and returns of good items) |
| **Stock out** | **Use on the farm** (for example feed used), sales of items, and **losses** |
| **Adjustment** | Corrects the stock for **damage, loss, or a counting difference**, with a **reason** |
| **Low stock** | An alert when the stock is **at or below the reorder level** |
| **Formula** | `Closing Stock = Opening + Stock In - Stock Out ± Adjustment` |
| **Valuation** | `Stock Value = Quantity × Unit Cost` |
| What I did | [ ] |

**Stock statement of the feed (Illustrative)**

| Movement | Bags | Value |
|----------|-----:|------:|
| **Opening stock** | 15 | 22,500 |
| Purchase (event 1) | +10 | +15,000 |
| Used by the cows (event 2) | −4 | −6,000 |
| Adjustment: damaged (event 3) | −1 | −1,500 |
| **Closing stock** | **20** | **30,000** |

**Low stock check:** with a **reorder level of 10 bags**, the stock of 20 is **fine**. Below 10, the system should **warn**.

### Rules to check

| Rule | Details |
|------|---------|
| Using more than the stock | Should be **rejected** (no negative stock) |
| Every adjustment | Needs a **reason**, and appears in the **audit trail** |
| **Inventory value** | Must equal the **Feed Stock** (or stock) balance in the **ledger** (30,000) |
| Accounting of a use | **Debit** the expense, **Credit** the stock |
| Accounting of an adjustment | **Debit** Stock Loss, **Credit** the stock |

---

## 5. Delivery & Return / Client Due

### 5.1 Delivery

| Item | Details |
|------|---------|
| **Purpose** | Record that the **goods or animals were delivered** to the client |
| **Typical fields** | **Delivery number**, **date**, **client**, **item or animal** (for example cow tag), **quantity**, **delivery address**, **vehicle and driver**, **received by**, **status** |
| **Statuses** | **Pending**, **Delivered**, **Cancelled** |
| **Effects** | A delivered cow is **no longer on the farm** (status **Sold** or **Delivered**). Delivered milk or items **leave the stock** |
| What I did | [ ] |

**Example:** cow **C-103** is **delivered** to **Customer E** on 15 December. Status: **Delivered**.

### 5.2 Return

| Item | Details |
|------|---------|
| **Purpose** | Handle goods or animals that **come back** from a client |
| **Typical fields** | **Return number**, **date**, **original sale or invoice**, **item and quantity**, **reason**, **condition** (good or spoiled), **value** |
| **Rules** | The return is **linked to the original sale**. The returned quantity **cannot exceed what was delivered** |
| **Stock effect** | **Good** items go **back to stock**. **Spoiled or damaged** items **do not** |
| **Money effect** | The return **reduces the client's due**, or is **refunded or kept as credit** (a **credit note**) |
| What I did | [ ] |

**Example (event 6):** Customer B returns **5 litres** of spoiled milk from invoice **INV-M-002**. Value: `5 × 60 = 300`. The milk is **spoiled, so the stock does not increase**. The **due of Customer B** falls from 3,000 to **2,700**.

### 5.3 Client Due

| Item | Details |
|------|---------|
| **Purpose** | Show **how much each client still owes**, and **since when** |
| **Formula** | `Client Due = Total Sales - Returns - Payments Received` |
| **Typical columns** | **Client, document (invoice or sale), date, amount, received, returned, due, age in days** |
| **Aging** | Groups the dues by age: for example **0 to 30 days**, **31 to 60**, and **over 60** |
| **Collection** | A payment from the client is recorded with a **Received Voucher**, and the **due decreases** |
| What I did | [ ] |

**Client due report on 15 December (Illustrative)**

| Client | Document | Date | Amount | Returned | Received | **Due** | Age |
|--------|----------|------|-------:|---------:|---------:|--------:|----:|
| Customer B | INV-M-002 (milk) | 14 Dec | 3,000 | 300 | 1,000 | **1,700** | 1 day |
| Customer E | Cow C-103 | 15 Dec | 120,000 | 0 | 70,000 | **50,000** | 0 days |
| **Total** | | | | | | **51,700** | |

**Customer B's due, step by step**

| Step | Event | Due |
|------|-------|----:|
| 1 | Milk invoice INV-M-002 (14 Dec) | 3,000 |
| 2 | Return of 5 litres (event 6) | 2,700 |
| 3 | Collection of 1,000 (event 7) | **1,700** |

**Check:** the **total client due (51,700)** must equal the **Customer Receivable** in the ledger (51,700).

---

## 6. Cow & Qurbani

During the **Qurbani season**, many clients **book a cow in advance**, pay an **advance**, and take **delivery before Eid**. The module handles the **booking, the sale, the delivery, and the payments**.

### The flow

```
Booking (animal reserved + advance received)
        ↓
Delivery of the cow (before Eid)
        ↓
Final payment received
        ↓
Sale completed (animal status = Sold)
```

| Stage | Animal status | Money |
|-------|---------------|-------|
| **Booked** | **Booked** (cannot be sold to someone else) | **Advance** received. It is kept as a **customer advance** (a liability) |
| **Delivered** | **Delivered** | The **sale is recorded**. The advance is **adjusted** against the price, and the **remaining amount** becomes the client's due |
| **Completed** | **Sold** | The **due is paid**, and the due becomes **0** |
| **Cancelled** | Back to **Available** | The advance is **refunded** or handled by the **cancellation rule** |

### Booking and Cow Sale

| Item | Details |
|------|---------|
| **Typical fields** | **Client** (name and phone), **animal** (tag, weight, breed), **price**, **advance**, **due**, **booking date**, **delivery date**, notes |
| **Calculation** | `Due = Price - Advance - Other Payments` |
| **Rules** | An animal can be **booked or sold only once** at a time. Payments **cannot exceed** the price |
| What I did | [ ] |

**Examples (events 4 and 5)**

| | Cow C-103 (sold) | Cow C-102 (booked) |
|---|------------------|--------------------|
| Client | Customer E | Customer D |
| Price | 120,000 | 180,000 |
| Received | 70,000 | **60,000 advance** |
| Due | **50,000** | 120,000 (to pay on delivery) |
| Animal status | **Delivered / Sold** | **Booked** |
| Accounting | Income **120,000** is recorded. The due goes to **Customer Receivable** | The advance is a **liability** (**Customer Advances**). **No income yet** |

> **Why an advance is not income yet:** the farm has **received money but not yet delivered the cow**. It is recorded as a **liability (Customer Advances)**, and becomes **income** when the sale is completed and delivered.

### Sale List

| Item | Details |
|------|---------|
| **Purpose** | The list of **all bookings and cow sales** |
| **Typical columns** | Number, date, client, animal tag, **price**, **received**, **due**, **status** (booked, delivered, completed, cancelled) |
| **Filters** | Date range, client, status, paid or due |
| **Totals** | **Total price**, **total received**, **total due** |
| What I checked | [ ] |

---

## 7. Account & Voucher

A **voucher** is the **record of one money transaction**. The two vouchers of today are the **Received Voucher** (money in) and the **Expense Voucher** (money out).

### Voucher rules

| Rule | Details |
|------|---------|
| **Unique number** | Every voucher has a **unique number** (for example `RV-...` for received and `EV-...` for expense) |
| **Date, head, amount** | A clear **date**, **account or head**, and **amount** |
| **Method** | **Cash, bank, or mobile banking** |
| **Narration** | A short **explanation** of the transaction |
| **Linked** | A voucher can be **linked to a sale, an invoice, or a purchase** (the due reduces when it is paid) |
| **Corrections** | A mistake is fixed with a **correction or reversal entry**, **not** by silently deleting |

### Received Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money received** |
| **Typical uses** | A **sale payment**, a **booking advance**, a **client due collection**, other income |
| **Entry** | **Debit** Cash or Bank, **Credit** the income, the customer receivable, or the customer advance |
| What I did | [ ] |

### Expense Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money paid out** |
| **Typical uses** | **Wages**, feed and medicine, a **supplier payment**, utilities, transport |
| **Entry** | **Debit** the expense (or the supplier payable), **Credit** Cash or Bank |
| What I did | [ ] |

### The vouchers of the day (Illustrative)

| Voucher | Type | Description | Entry (Debit / Credit) | Amount |
|---------|------|-------------|------------------------|-------:|
| RV-A | Received | Cow C-103, amount received from Customer E | Cash / Cow Sales Income and Customer Receivable | 70,000 |
| RV-B | Received | **Advance** for cow C-102 from Customer D | Cash / **Customer Advances** | 60,000 |
| RV-C | Received | **Due collected** from Customer B | Cash / Customer Receivable | 1,000 |
| EV-A | Expense | **Part payment** for the feed purchase | (part of the purchase) Cash | 5,000 |
| EV-B | Expense | **Wages** | Wages Expense / Cash | 8,000 |

### Ledger Summary for 15 December (Illustrative)

| Account | Opening | Debit | Credit | Closing |
|---------|--------:|------:|-------:|--------:|
| Cash | 331,000 | 131,000 | 13,000 | **449,000 Dr** |
| Customer Receivable | 3,000 | 50,000 | 1,300 | **51,700 Dr** |
| Feed Stock | 22,500 | 15,000 | 7,500 | **30,000 Dr** |
| Feed Expense | 7,500 | 6,000 | 0 | **13,500 Dr** |
| Stock Loss | 0 | 1,500 | 0 | **1,500 Dr** |
| Wages Expense | 0 | 8,000 | 0 | **8,000 Dr** |
| Medicine Expense | 5,000 | 0 | 0 | **5,000 Dr** |
| Milk Sales Return | 0 | 300 | 0 | **300 Dr** |
| Supplier Payable | 10,000 Cr | 0 | 10,000 | **20,000 Cr** |
| Customer Advances | 0 | 0 | 60,000 | **60,000 Cr** |
| Cow Sales Income | 150,000 Cr | 0 | 120,000 | **270,000 Cr** |
| Milk Sales Income | 9,000 Cr | 0 | 0 | **9,000 Cr** |
| Owner's Capital | 200,000 Cr | 0 | 0 | **200,000 Cr** |
| **Total of the day** | | **211,800** | **211,800** | Balanced |

**Closing check:** total debit balances `449,000 + 51,700 + 30,000 + 13,500 + 1,500 + 8,000 + 5,000 + 300 = 559,000`, and total credit balances `20,000 + 60,000 + 270,000 + 9,000 + 200,000 = 559,000`. They are **equal**.

### How the areas agree with the ledger

| Area | Figure | Ledger account | Ledger figure |
|------|--------|----------------|--------------:|
| **Inventory** (feed value) | 30,000 | Feed Stock | **30,000** |
| **Client Due** report | 51,700 | Customer Receivable | **51,700** |
| **Booking advances** (Customer D) | 60,000 | Customer Advances | **60,000** |
| **Supplier due** (10,000 + 10,000) | 20,000 | Supplier Payable | **20,000** |
| **Cow sales** (150,000 + 120,000) | 270,000 | Cow Sales Income | **270,000** |
| **Cash** (opening + in − out) | 449,000 | Cash | **449,000** |

---

## 8. Verification Checklist

| Check | Result |
|-------|--------|
| **Purchase:** total, paid, and due are calculated correctly | [ ] |
| **Purchase:** the **stock increases** and the **supplier payable** increases | [ ] |
| **Inventory:** closing = opening + in − out ± adjustment | [ ] |
| **Inventory:** using more than the stock is **rejected** | [ ] |
| **Inventory:** an **adjustment** needs a reason and appears in the audit trail | [ ] |
| **Inventory:** the **low stock** alert appears at the reorder level | [ ] |
| **Delivery:** the status changes to **Delivered**, and the animal or item **leaves the stock** | [ ] |
| **Return:** cannot exceed the delivered quantity | [ ] |
| **Return:** **good** items go back to stock, **spoiled** items do not | [ ] |
| **Return:** the **client due decreases** | [ ] |
| **Client Due:** due = sales − returns − payments | [ ] |
| **Client Due:** **aging** groups are correct, and the total equals the ledger receivable | [ ] |
| **Booking:** the animal status is **Booked**, and it cannot be booked or sold again | [ ] |
| **Booking:** the **advance** is a **liability** until the sale is completed | [ ] |
| **Cow Sale:** due = price − paid, and payments cannot exceed the price | [ ] |
| **Sale List** totals are correct | [ ] |
| **Vouchers:** unique numbers, and the right debit and credit | [ ] |
| **Vouchers:** a paid voucher **reduces the due** of the linked sale or purchase | [ ] |
| **Ledger Summary:** total debit = total credit | [ ] |
| **Invalid input** (negative amount, letters, empty required fields) shows a **validation message** | [ ] |

---

## 9. Observations, Issues, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Purchase & Inventory | [ ] |
| Delivery & Return / Client Due | [ ] |
| Cow & Qurbani | [ ] |
| Account & Voucher | [ ] |
| Good features | [ ] |
| Missing features | [ ] |

### Issues found

| # | Module / page | Issue | Severity | Status |
|---|---------------|-------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

### Questions to ask

- [ ] How is a **booking advance** recorded in the accounts: as a **liability** until delivery, or directly as income?
- [ ] What happens to the **advance** when a **booking is cancelled**?
- [ ] Is the **client due** updated automatically by a **Received Voucher**?
- [ ] Does a **return** create a **credit note**, and does it reduce the client due automatically?
- [ ] Is a **reorder level** set for each item?
- [ ] [Your question]

### Next steps

- [ ] Test the **complete Qurbani flow**: booking, advance, delivery, final payment, and the **cancellation** case
- [ ] Test **partial returns** and **returns after a payment**
- [ ] Check that the **client due, inventory, and ledger agree** after several transactions
- [ ] Test the **remaining modules** of the system

---

## Glossary

| Term | Meaning |
|------|---------|
| **Inventory** | The **stock** of items the farm holds, with its quantity and value |
| **Stock adjustment** | A **correction** of the stock for damage, loss, or a counting difference |
| **Reorder level** | The stock level at which a **new purchase** is needed |
| **Delivery** | Handing the goods or animals **over to the client** |
| **Return / Credit note** | Goods that **come back**, and the **document** that reduces what the client owes |
| **Client due** | Money a client **still owes** |
| **Aging** | Grouping the dues by **how old** they are |
| **Booking / Advance** | **Reserving** an animal and paying **part of the price** in advance |
| **Customer advance** | Money received **before delivery**, recorded as a **liability** |
| **Qurbani** | The sacrifice of an animal during **Eid-ul-Adha** |
| **Voucher** | A record of **one money transaction** (received or paid) |

---

## Summary

- **Purchase & Inventory:** a purchase **increases the stock** and the **supplier payable**. Using feed **reduces the stock** and creates an **expense**. An **adjustment** corrects damage or loss with a reason. `Closing Stock = Opening + In − Out ± Adjustment`, and the **inventory value must equal the stock account** in the ledger.
- **Delivery & Return / Client Due:** a **delivery** moves the goods or the animal to the client. A **return** is linked to the original sale, puts **good** items back in stock (not spoiled ones), and **reduces the due**. `Client Due = Sales − Returns − Payments`, shown with **aging**, and it must equal the **receivable** in the ledger.
- **Cow & Qurbani:** a **booking** reserves the animal and takes an **advance**, which stays a **liability** until the cow is delivered. The **sale** then becomes **income**, and the **remaining amount** is the client's due.
- **Account & Voucher:** **Received Vouchers** (money in) and **Expense Vouchers** (money out) record the cash. Every voucher has a unique number, the right debit and credit, and **corrections are made by reversal entries**.
- A correct system keeps **inventory, client due, advances, supplier payable, and cash in agreement with the ledger**, and the **total debit equals the total credit**.