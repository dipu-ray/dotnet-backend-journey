# Work Report: Farm Management Recap, Private Application Check, and Sales Management Backend Foundation

**Date:** 19 December 2026

Today's work:

1. **Recap** of the Farm Management System
2. **Entry and check** of a private application
3. **Backend foundation and database architecture** of the Sales Management System: the **`Category`** and **`Unit`** entities

> **Note:** the code in Part 3 is from today's work. Where this report adds **Proposed** or **Illustrative** parts (entity configuration, migration, seed data, and rules), they are suggestions to complete the foundation, and the real project may differ. The private application in Part 2 is not named, so it has **fill-in spaces** (`[ ... ]`).

## Table of Contents
- [1. Work Done Today](#1-work-done-today)
- [Part 1: Farm Management System Recap](#part-1-farm-management-system-recap)
- [Part 2: Entry and Check of a Private Application](#part-2-entry-and-check-of-a-private-application)
- [Part 3: Sales Management System: Backend Foundation and Database Architecture](#part-3-sales-management-system-backend-foundation-and-database-architecture)
  - [1. Goal](#1-goal)
  - [2. Architecture Context](#2-architecture-context)
  - [3. Category Entity](#3-category-entity)
  - [4. Unit Entity](#4-unit-entity)
  - [5. Relationships](#5-relationships)
  - [6. Completing the Foundation](#6-completing-the-foundation)
  - [7. Business Rules](#7-business-rules)
  - [8. Next Steps](#8-next-steps)
  - [9. Verification Checklist](#9-verification-checklist)
- [Observations, Issues, and Next Steps](#observations-issues-and-next-steps)
- [Summary](#summary)

---

## 1. Work Done Today

| # | Area | Topic | What was done | Status |
|---|------|-------|---------------|--------|
| 1 | Farm Management | **Recap** of the system | [ ] | [Done] |
| 2 | Private application | **Data entry and check** | [ ] | [ ] |
| 3 | Sales Management | **Category.cs** created | Entity created | Done |
| 4 | Sales Management | **Unit.cs** created | Entity created | Done |
| 5 | Sales Management | Database configuration, migration, and the rest of the foundation | [ ] | [Pending / Done] |

---

# Part 1: Farm Management System Recap

## The modules

| Module | Features |
|--------|----------|
| **Animals** | Animal Setup, Animal Details, Feed Records, Animal Report, Semen Info |
| **Production** | Farm Production (milk and other products) |
| **Purchase & Inventory** | Item Purchase, stock in and out, adjustment, low stock |
| **Delivery & Return / Client Due** | Delivery, return and credit note, client due with aging |
| **Cow & Qurbani** | Booking with advance, Cow Sale, Sale List |
| **Invoices** | Milk production sell or invoice |
| **Dashboard** | Vaccination Due, Pregnancy / Delivery |
| **Account & Voucher** | Received Voucher, Expense Voucher, Journal Voucher, Contra Voucher |
| **Reports** | Cow Sales Report, Profit Report, Ledger Summary, Transaction, Cash Flow, Balance Sheet, Trial Balance |

## How the system fits together

```
Animal Setup -> Animal Details -> Feed Records (feed cost) ─┐
Item Purchase -> Inventory (stock) ─────────────────────────┤
Farm Production -> Milk Invoice ────────────────────────────┤
Cow Booking / Cow Sale -> Delivery / Return -> Client Due ──┤
                                                            ▼
        Vouchers (Received, Expense, Journal, Contra)  ->  Ledger
                                                            │
                          Trial Balance -> Profit Report, Cash Flow, Balance Sheet
```

## Key formulas

| Topic | Formula |
|-------|---------|
| Purchase and invoice | `Line Total = Quantity × Rate`, `Due = Total - Paid` |
| Inventory | `Closing Stock = Opening + In - Out ± Adjustment` |
| Client due | `Client Due = Sales - Returns - Payments` |
| Vaccination due | `Next Due = Last Date + Interval` |
| Delivery (cow) | `Expected Delivery = Breeding Date + about 283 days` |
| Debit and credit | Assets and expenses increase with **Debit**. Liabilities, equity, and income increase with **Credit** |
| Trial balance | `Total Debit = Total Credit` |
| Profit | `Profit = Income - Expenses` |
| Balance sheet | `Assets = Liabilities + Equity` |
| Cash flow | `Closing Cash = Opening Cash + In - Out` |

## What must agree

| Area | Must equal |
|------|-----------|
| Inventory value | The **stock account** in the ledger |
| Client Due report | The **Customer Receivable** in the ledger |
| Booking advances | The **Customer Advances** (a liability) in the ledger |
| Supplier due | The **Supplier Payable** in the ledger |
| Closing cash (Cash Flow) | **Cash** in the ledger and in the Balance Sheet |
| Profit in the Profit Report | The profit shown in the **Balance Sheet** equity |

## Lessons learned

| # | Lesson |
|---|--------|
| 1 | Every transaction has **equal debit and credit**, so the **books always balance** |
| 2 | A **booking advance** is a **liability** until the animal is delivered, and only then becomes **income** |
| 3 | A **return** reduces the client due, and only **good** items go back to stock |
| 4 | **Corrections** use a **journal voucher** (reversal), never silent deletion |
| 5 | A balanced **trial balance** proves the **arithmetic**, not that every entry is right |
| 6 | **All reports come from the same transactions**, so they must **agree** with each other |

## How it relates to the Sales Management System

| Farm Management | Sales Management System |
|-----------------|-------------------------|
| Item Purchase | **Purchase** module (stock in, supplier payable) |
| Inventory | **Stock** (stock in, stock out, adjustment) |
| Cow Sale, Milk Invoice | **Sales** (sale, sale details, discount, net amount) |
| Delivery & Return | **Sales Return** (return quantity validation, good or damaged) |
| Client Due | **Customer due** (total minus paid) |
| Received and Expense Vouchers | **Payments** (customer and supplier payments, credit ledger) |
| Ledger, Trial Balance | The **ledger transactions** of customer and supplier credit |

---

# Part 2: Entry and Check of a Private Application

| Item | Details |
|------|---------|
| Application | [Name of the private application] |
| Purpose | **Enter data** and **check** that the application works and the data is correct |
| Date | 19 December 2026 |
| Role / account used | [ ] |

## What was entered

| # | Module | Data entered | Records | Result |
|---|--------|--------------|---------|--------|
| 1 | [ ] | [ ] | [ ] | [OK / Problem found] |
| 2 | [ ] | [ ] | [ ] | [ ] |
| 3 | [ ] | [ ] | [ ] | [ ] |

## What was checked

| Check | Result |
|-------|--------|
| The entered data is **saved** and appears in the **lists** | [ ] |
| The data is **correct** against the source | [ ] |
| **Required fields** and **validation** work | [ ] |
| **Duplicates** are handled | [ ] |
| **Calculations** (totals, due, stock) are correct | [ ] |
| **Reports** show the entered data | [ ] |
| **Edit and delete** work | [ ] |

## Good practices followed

| Practice | Why |
|----------|-----|
| Enter data **exactly as in the source** | Avoids mistakes |
| Use **consistent formats** (names, dates, units) | Search and reports work |
| **Search before adding** | Avoids duplicates |
| **Verify** after entering (count and totals) | Finds missing or wrong records |

## Problems found

| # | Module | Problem | Severity | Status |
|---|--------|---------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

---

# Part 3: Sales Management System: Backend Foundation and Database Architecture

## 1. Goal

Lay the **foundation** of the backend: the **entities** and the **database design** on which the rest of the system will be built. Today's step created the two **lookup entities**, **`Category`** and **`Unit`**, which classify the products.

| Entity | Purpose |
|--------|---------|
| **Category** | Groups the products (for example Food, Beverages, Household) |
| **Unit** | The unit of measure of a product (for example Piece, Kilogram, Litre) |

## 2. Architecture Context

The entities belong to the **Model** layer of the layered architecture.

```text
SalesManagement/
├── SalesManagement.API      (controllers)
├── SalesManagement.BLL      (services)
├── SalesManagement.DAL      (DbContext, repositories, migrations)
├── SalesManagement.Model
│   └── Entities
│       ├── Category.cs      <- created today
│       └── Unit.cs          <- created today
└── SalesManagement.UI
```

| Layer | Role for these entities |
|-------|-------------------------|
| **Model** | The entity classes `Category` and `Unit` |
| **DAL** | `DbSet`s, the entity configuration, and the migration |
| **BLL** | The services with the business rules (for example a duplicate name check) |
| **API** | The controllers (endpoints) |

---

## 3. Category Entity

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

### Properties

| Property | Type | Meaning |
|----------|------|---------|
| `Id` | `int` | The **primary key** (by convention, EF Core makes it an auto-increment identity) |
| `Name` | `string` | The category name. **Required.** It starts as an empty string, so it is **never `null`** |
| `Description` | `string?` | An **optional** description. The `?` means it **can be `null`** |
| `IsActive` | `bool` | Whether the category is **in use**. The **default is `true`** |
| `Products` | `ICollection<Product>` | The **products of this category** (a **navigation property**) |

### Why these choices

| Choice | Reason |
|--------|--------|
| `= string.Empty` | With **nullable reference types**, a non-optional string must not be `null`. This avoids warnings and null errors |
| `string?` for `Description` | **Shows clearly** that the description is optional |
| `IsActive = true` | A new category is **active** unless set otherwise |
| `= new List<Product>()` | The collection is **never `null`**, so `category.Products.Add(...)` is safe |
| **Navigation property** | EF Core uses it to define the **one-to-many relationship** and to load the products of a category |

> **Notes:** `Product` must exist in the same namespace (`SalesManagement.Model.Entities`), or the build fails. `ICollection<T>` and `List<T>` come from `System.Collections.Generic`, which is **included automatically** when the project uses **implicit usings** (otherwise add `using System.Collections.Generic;`). The pasted code starts with an invisible **BOM character** (the file is saved as UTF-8 with BOM), which is **harmless**.

---

## 4. Unit Entity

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

### Properties

| Property | Type | Meaning |
|----------|------|---------|
| `Id` | `int` | The **primary key** |
| `Name` | `string` | The full name, for example **Kilogram** |
| `ShortName` | `string` | The short form, for example **kg** |
| `IsActive` | `bool` | Whether the unit is **in use** (default `true`) |
| `Products` | `ICollection<Product>` | The **products sold in this unit** |

**Examples (Illustrative)**

| Name | ShortName |
|------|-----------|
| Piece | pcs |
| Kilogram | kg |
| Gram | g |
| Litre | L |
| Dozen | doz |
| Box | box |

**Why a separate `Unit` entity?** The unit is **chosen from a list** instead of being typed in for each product. This keeps the names **consistent** (no "KG", "Kg", and "kilo" for the same unit), and **changes in one place**.

---

## 5. Relationships

```
Category (1) ────< Product >──── (1) Unit
```

| Relationship | Type | Meaning |
|--------------|------|---------|
| **Category → Product** | One-to-Many | One category has **many products**. A product belongs to **one category** |
| **Unit → Product** | One-to-Many | One unit is used by **many products**. A product has **one unit** |

### What the `Product` entity needs (Proposed)

The relationships are completed on the **many** side (the product), with a **foreign key** and a **navigation property**.

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // ...price, stock, and the other properties

    public int CategoryId { get; set; }                 // foreign key
    public Category Category { get; set; } = null!;     // navigation property

    public int UnitId { get; set; }                     // foreign key
    public Unit Unit { get; set; } = null!;             // navigation property
}
```

| Part | Meaning |
|------|---------|
| `CategoryId`, `UnitId` | The **foreign keys** stored in the `Products` table |
| `Category`, `Unit` | The **navigation properties** to the related objects |
| `= null!` | Tells the compiler that EF Core will fill it (it is not `null` after loading) |

---

## 6. Completing the Foundation

> **Proposed steps.** They complete the foundation around the two new entities.

### 6.1 DbContext

```csharp
public DbSet<Category> Categories { get; set; }
public DbSet<Unit> Units { get; set; }
```

### 6.2 Entity configuration (Illustrative)

```csharp
modelBuilder.Entity<Category>(entity =>
{
    entity.HasKey(c => c.Id);
    entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
    entity.Property(c => c.Description).HasMaxLength(500);
    entity.HasIndex(c => c.Name).IsUnique();                // no duplicate category names
});

modelBuilder.Entity<Unit>(entity =>
{
    entity.HasKey(u => u.Id);
    entity.Property(u => u.Name).IsRequired().HasMaxLength(50);
    entity.Property(u => u.ShortName).IsRequired().HasMaxLength(10);
    entity.HasIndex(u => u.Name).IsUnique();                // no duplicate unit names
});

modelBuilder.Entity<Product>(entity =>
{
    entity.HasOne(p => p.Category)
          .WithMany(c => c.Products)
          .HasForeignKey(p => p.CategoryId)
          .OnDelete(DeleteBehavior.Restrict);               // a category in use cannot be deleted

    entity.HasOne(p => p.Unit)
          .WithMany(u => u.Products)
          .HasForeignKey(p => p.UnitId)
          .OnDelete(DeleteBehavior.Restrict);               // a unit in use cannot be deleted
});
```

| Setting | Purpose |
|---------|---------|
| `IsRequired()` | The column is **NOT NULL** |
| `HasMaxLength(...)` | Limits the size (`nvarchar(100)` instead of `nvarchar(max)`) |
| `HasIndex(...).IsUnique()` | The database **rejects duplicate names** |
| `DeleteBehavior.Restrict` | **Prevents deleting** a category or unit that still has products |

### 6.3 Tables that result (Illustrative)

| Table | Columns |
|-------|---------|
| **Categories** | `Id` (PK, identity), `Name` (`nvarchar(100)`, NOT NULL, unique), `Description` (`nvarchar(500)`, NULL), `IsActive` (`bit`, NOT NULL) |
| **Units** | `Id` (PK, identity), `Name` (`nvarchar(50)`, NOT NULL, unique), `ShortName` (`nvarchar(10)`, NOT NULL), `IsActive` (`bit`, NOT NULL) |
| **Products** (new columns) | `CategoryId` (FK to Categories), `UnitId` (FK to Units) |

> The C# default `IsActive = true` applies when an object is **created in code**. For a **default in the database** as well, configure `HasDefaultValue(true)`.

### 6.4 Migration (Illustrative)

```powershell
Add-Migration AddCategoryAndUnit -Project SalesManagement.DAL -StartupProject SalesManagement.API
Update-Database -Project SalesManagement.DAL -StartupProject SalesManagement.API
```

**If the `Products` table already contains data:** adding a **required** `CategoryId` and `UnitId` needs a **value for the existing rows**. Create a **default category and unit** first (or make the keys optional for the first migration), or the migration will fail.

### 6.5 Seed data (Illustrative)

Start the lookup tables with common values.

| Units | |
|-------|-|
| Piece | pcs |
| Kilogram | kg |
| Litre | L |
| Dozen | doz |

| Categories (examples) |
|-----------------------|
| Food |
| Beverages |
| Household |
| Stationery |

---

## 7. Business Rules

| # | Rule | Why |
|---|------|-----|
| 1 | A category or unit **name is required** | No empty names |
| 2 | A **name must be unique** | No duplicates in the dropdowns |
| 3 | A **category or unit that has products cannot be deleted** | It would leave products without a category or unit |
| 4 | Use **`IsActive = false`** to retire a category or unit | The products stay, but the item **disappears from the dropdowns** of new products |
| 5 | A **product must have a category and a unit** | Every product is classified and measured |
| 6 | Only **active** categories and units are offered in the **Product form** | Prevents choosing a retired item |

---

## 8. Next Steps

| # | Step | Layer |
|---|------|-------|
| 1 | Add the **`DbSet`s** and the **entity configuration** | DAL |
| 2 | Update **`Product`** with the foreign keys and navigation properties | Model |
| 3 | Create the **migration** and update the database | DAL |
| 4 | Add the **repositories** (or use the generic repository) and the **Unit of Work** entries | DAL |
| 5 | Create the **DTOs**: create, update, and response DTOs for `Category` and `Unit` | Model |
| 6 | Create the **services** with the rules (duplicate name, delete protection) | BLL |
| 7 | Create the **controllers**: `GET`, `GET by id`, `POST`, `PUT`, `DELETE` (or deactivate) | API |
| 8 | Register the services in **Dependency Injection** | API |
| 9 | **Test** the endpoints in Swagger | API |
| 10 | Add the **category and unit dropdowns** to the **Product form** in the UI | UI |

**Endpoints (Proposed)**

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/Categories` | List the categories |
| GET | `/api/Categories/{id}` | One category |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete (blocked if it has products) |
| GET / POST / PUT / DELETE | `/api/Units` ... | The same set for units |

---

## 9. Verification Checklist

| Check | Result |
|-------|--------|
| `Category.cs` and `Unit.cs` are in `SalesManagement.Model/Entities` and the **solution builds** | [ ] |
| `Product` has `CategoryId`, `Category`, `UnitId`, and `Unit` | [ ] |
| The `DbSet`s and the configuration are added | [ ] |
| The **migration** is created and **applied** without errors | [ ] |
| The `Categories` and `Units` tables exist with the right columns and the **unique index** | [ ] |
| The **foreign keys** from `Products` exist | [ ] |
| A **duplicate name** is rejected | [ ] |
| A category or unit **with products cannot be deleted** | [ ] |
| A new product **requires** a category and a unit | [ ] |

---

## Observations, Issues, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Farm Management recap | [ ] |
| Private application | [ ] |
| Backend foundation | [ ] |

### Issues found

| # | Area | Issue | Severity | Status |
|---|------|-------|----------|--------|
| 1 | [ ] | [ ] | [ ] | [ ] |

### Next steps

- [ ] Complete the **foundation steps** of section 8 for `Category` and `Unit`
- [ ] Add the remaining entities in the same way (**Product**, **Customer**, **Sale**, **SaleDetail**, and so on)
- [ ] Apply the **same lookup pattern** (entity, configuration, rules, DTOs, service, controller) to any other lookup entity (for example **Brand**)

---

## Summary

- **Farm Management recap:** the system links **animals, production, purchase and inventory, delivery and return, cow booking and sale, vouchers, and reports** through the **ledger**. Every transaction has **equal debit and credit**, and **all reports agree** because they come from the **same transactions**.
- **Private application:** data was **entered and checked** (saving, correctness, validation, calculations, and reports), with the details recorded above.
- **Backend foundation:** the **`Category`** and **`Unit`** entities were created in `SalesManagement.Model/Entities`. Each has an `Id`, a required `Name`, an `IsActive` flag (default `true`), and a **`Products` navigation property**. `Category` also has an optional `Description`, and `Unit` has a `ShortName`.
- **Relationships:** **Category → Product** and **Unit → Product** are **one-to-many**. The `Product` entity completes them with the **foreign keys** `CategoryId` and `UnitId`.
- **Next:** the **DbContext configuration** (required fields, maximum lengths, unique names, `Restrict` delete behavior), the **migration**, and the **repositories, DTOs, services, controllers, and the Product form dropdowns**.