# Farm Management System: Purchase, Delivery, Cow & Qurbani, and Accounts Work Report

**Date:** 15 December 2026  
**System:** Farm Management System

> **Note:** I do not have the screens or data of the system, so this report explains **what each area is for**, the **typical fields, formulas, and rules**, and how the areas **connect**.

## Table of Contents
- [1. Overview](#1-overview)
- [2. Purchase & Inventory](#2-purchase--inventory)
- [3. Delivery & Return / Client Due](#3-delivery--return--client-due)
- [4. Cow & Qurbani](#4-cow--qurbani)
- [5. Account & Voucher](#5-account--voucher)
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

---

## 2. Purchase & Inventory

### 2.1 Purchase (Item Purchase)

| Item | Details |
|------|---------|
| **Purpose** | Record the **items bought** (feed, medicine, equipment, supplies) from a supplier |
| **Typical fields** | **Supplier**, **date**, **items**, **quantity**, **unit price**, **total**, **paid amount**, **due** |
| **Calculation** | `Line Total = Quantity × Unit Price`, and `Due = Total - Paid` |
| **Effects** | The **stock increases**, and the **supplier payable** increases by the due amount |

### 2.2 Inventory

| Item | Details |
|------|---------|
| **Purpose** | Know **how much of each item is in stock**, and **what it is worth** |
| **Stock in** | **Purchases** (and returns of good items) |
| **Stock out** | **Use on the farm** (for example feed used), sales of items, and **losses** |
| **Adjustment** | Corrects the stock for **damage, loss, or a counting difference**, with a **reason** |
| **Low stock** | An alert when the stock is **at or below the reorder level** |
| **Formula** | `Closing Stock = Opening + Stock In - Stock Out ± Adjustment` |
| **Valuation** | `Stock Value = Quantity × Unit Cost` |

---

## 3. Delivery & Return / Client Due

### 3.1 Delivery

| Item | Details |
|------|---------|
| **Purpose** | Record that the **goods or animals were delivered** to the client |
| **Typical fields** | **Delivery number**, **date**, **client**, **item or animal** (for example cow tag), **quantity**, **delivery address**, **vehicle and driver**, **received by**, **status** |
| **Statuses** | **Pending**, **Delivered**, **Cancelled** |
| **Effects** | A delivered cow is **no longer on the farm** (status **Sold** or **Delivered**). Delivered milk or items **leave the stock** |

### 3.2 Return

| Item | Details |
|------|---------|
| **Purpose** | Handle goods or animals that **come back** from a client |
| **Typical fields** | **Return number**, **date**, **original sale or invoice**, **item and quantity**, **reason**, **condition** (good or spoiled), **value** |
| **Rules** | The return is **linked to the original sale**. The returned quantity **cannot exceed what was delivered** |
| **Stock effect** | **Good** items go **back to stock**. **Spoiled or damaged** items **do not** |
| **Money effect** | The return **reduces the client's due**, or is **refunded or kept as credit** (a **credit note**) |

### 3.3 Client Due

| Item | Details |
|------|---------|
| **Purpose** | Show **how much each client still owes**, and **since when** |
| **Formula** | `Client Due = Total Sales - Returns - Payments Received` |
| **Typical columns** | **Client, document (invoice or sale), date, amount, received, returned, due, age in days** |
| **Aging** | Groups the dues by age: for example **0 to 30 days**, **31 to 60**, and **over 60** |
| **Collection** | A payment from the client is recorded with a **Received Voucher**, and the **due decreases** |

---

## 4. Cow & Qurbani

### Booking and Cow Sale

| Item | Details |
|------|---------|
| **Typical fields** | **Client** (name and phone), **animal** (tag, weight, breed), **price**, **advance**, **due**, **booking date**, **delivery date**, notes |
| **Calculation** | `Due = Price - Advance - Other Payments` |
| **Rules** | An animal can be **booked or sold only once** at a time. Payments **cannot exceed** the price |

### Sale List

| Item | Details |
|------|---------|
| **Purpose** | The list of **all bookings and cow sales** |
| **Typical columns** | Number, date, client, animal tag, **price**, **received**, **due**, **status** (booked, delivered, completed, cancelled) |
| **Filters** | Date range, client, status, paid or due |
| **Totals** | **Total price**, **total received**, **total due** |

---

## 5. Account & Voucher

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

### Expense Voucher

| Item | Details |
|------|---------|
| **Purpose** | Record **money paid out** |
| **Typical uses** | **Wages**, feed and medicine, a **supplier payment**, utilities, transport |
| **Entry** | **Debit** the expense (or the supplier payable), **Credit** Cash or Bank |

---

## Summary

- **Purchase & Inventory:** a purchase **increases the stock** and the **supplier payable**. Using feed **reduces the stock** and creates an **expense**. An **adjustment** corrects damage or loss with a reason. `Closing Stock = Opening + In − Out ± Adjustment`, and the **inventory value must equal the stock account** in the ledger.
- **Delivery & Return / Client Due:** a **delivery** moves the goods or the animal to the client. A **return** is linked to the original sale, puts **good** items back in stock (not spoiled ones), and **reduces the due**. `Client Due = Sales − Returns − Payments`, shown with **aging**, and it must equal the **receivable** in the ledger.
- **Cow & Qurbani:** a **booking** reserves the animal and takes an **advance**, which stays a **liability** until the cow is delivered. The **sale** then becomes **income**, and the **remaining amount** is the client's due.
- **Account & Voucher:** **Received Vouchers** (money in) and **Expense Vouchers** (money out) record the cash. Every voucher has a unique number, the right debit and credit, and **corrections are made by reversal entries**.
- A correct system keeps **inventory, client due, advances, supplier payable, and cash in agreement with the ledger**, and the **total debit equals the total credit**.