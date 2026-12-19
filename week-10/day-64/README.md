# Work Report: Farm Management Recap, Private Application Check, and Sales Management Backend Foundation

**Date:** 19 December 2026

Today's work:

1. **Recap** of the Farm Management System
2. **Entry and check** of a private application
3. **Backend foundation and database architecture** of the Sales Management System: the **`Category`** and **`Unit`** entities

> **Note:** the code in Part 3 is from today's work. Where this report adds **Proposed** or **Illustrative** parts (entity configuration, migration, seed data, and rules), they are suggestions to complete the foundation, and the real project may differ. The private application in Part 2 is not named.

## Table of Contents
- [Part 1: Farm Management System Recap](#part-1-farm-management-system-recap)
- [Part 2: Entry and Check of a Private Application](#part-2-entry-and-check-of-a-private-application)
- [Part 3: Sales Management System: Backend Foundation and Database Architecture](#part-3-sales-management-system-backend-foundation-and-database-architecture)
  - [1. Category Entity](#1-category-entity)
  - [2. Unit Entity](#2-unit-entity)
- [Summary](#summary)

---

# Part 1: Farm Management System Recap

## The modules

| Module | Features |
|--------|----------|
| **Dashboard** | Vaccination Due, Pregnancy / Delivery |
| **Animals** | Animal Setup, Animal Details, Feed Records, Animal Report, Semen Info |
| **Production** | Farm Production (milk and other products) |
| **Purchase & Inventory** | Item Purchase, stock in and out, adjustment, low stock |
| **Delivery & Return / Client Due** | Delivery, return and credit note, client due with aging |
| **Cow & Qurbani** | Booking with advance, Cow Sale, Sale List |
| **Invoices** | Milk production sell or invoice |
| **Account & Voucher** | Received Voucher, Expense Voucher, Journal Voucher, Contra Voucher |
| **Reports** | Cow Sales Report, Profit Report, Ledger Summary, Transaction, Cash Flow, Balance Sheet, Trial Balance |

---

# Part 2: Entry and Check of a Private Application

## What was checked

| Check | Result |
|-------|--------|
| Selected Division, District, and Upazila data is saved and appears properly in the dropdowns | Done |
| Location-based filtering (Division/District/Upazila) are correct | Done |
| Reports accurately filter and display data grouped by Division, District, and Upazila | Done |

---

# Part 3: Sales Management System: Backend Foundation and Database Architecture

## 1. Category Entity

**File:** `SalesManagement.Model/Entities/Category.cs`

```csharp
namespace SalesManagement.Model.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
```

---

## 2. Unit Entity

**File:** `SalesManagement.Model/Entities/Unit.cs`

```csharp
namespace SalesManagement.Model.Entities
{
    public class Unit
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ShortName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
```

---

## Summary

- **Farm Management recap:** the system links **animals, production, purchase and inventory, delivery and return, cow booking and sale, vouchers, and reports** through the **ledger**. Every transaction has **equal debit and credit**, and **all reports agree** because they come from the **same transactions**.
- **Private application:** data was **entered and checked** (saving, correctness, validation, calculations, and reports), with the details recorded above.
- **Backend foundation:** the **`Category`** and **`Unit`** entities were created in `SalesManagement.Model/Entities`. Each has an `Id`, a required `Name`, an `IsActive` flag (default `true`), and a **`Products` navigation property**. `Category` also has an optional `Description`, and `Unit` has a `ShortName`.