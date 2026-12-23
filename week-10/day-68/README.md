# Sales Management System: Development Log

**Date:** 23 December 2026  
**Phase:** Phase 01, Backend Foundation  
**Focus:** Entity navigation properties and Entity Framework Core relationship configuration  
**Status:** Phase 01 Backend Foundation, **Final Audit In Progress**

> **About this document:** the work, the delete behaviors, the build result, the migration check, and the next steps come from today's development log. Sections marked **Illustrative** or **Proposed** add code sketches, explanations, and suggestions. The real code in the project may differ, so confirm it against the source.

## Table of Contents
- [1. Summary of Today's Work](#1-summary-of-todays-work)
- [2. Navigation Properties Added](#2-navigation-properties-added)
- [3. ApplicationDbContext Updated](#3-applicationdbcontext-updated)
- [4. Build Verification](#4-build-verification)
- [5. EF Core Migration Verification](#5-ef-core-migration-verification)
- [6. Phase 01 Progress](#6-phase-01-progress)
- [7. Pending Tasks](#7-pending-tasks)
- [8. Next Session: Starting Point](#8-next-session-starting-point)
- [9. Phase 01 Final Checklist](#9-phase-01-final-checklist)
- [Summary](#summary)

---

## 1. Summary of Today's Work

Today's work focused on **reviewing and improving the entity navigation properties** and the **Entity Framework Core relationship configurations** of the **Purchase-related** entities.

| # | Work item | Result |
|---|-----------|--------|
| 1 | **Navigation properties** added to four entities | Done |
| 2 | **`ApplicationDbContext`** relationship configuration updated | Done |
| 3 | **Solution build** | **Successful** |
| 4 | **EF Core pending model changes check** | **No new migration required** |

---

## 2. Navigation Properties Added

The following entity files were updated.

| Entity | Navigation property added |
|--------|---------------------------|
| **`Product.cs`** | `ICollection<PurchaseDetail> PurchaseDetails` |
| **`Purchase.cs`** | `Supplier` and `ICollection<PurchaseDetail> PurchaseDetails` |
| **`PurchaseDetail.cs`** | `Purchase` and `Product` |
| **`Supplier.cs`** | `ICollection<Purchase> Purchases` |

These navigation properties make it **easier to access related entities** through Entity Framework Core.

### What a navigation property is

A **navigation property** is a property that **points to a related entity** (or to a collection of related entities). It lets you move from one object to its related objects in C# code, for example `purchase.Supplier.Name`, instead of writing a join by hand.

| Kind | Type | Meaning | Example |
|------|------|---------|---------|
| **Reference navigation** | A single entity (`Supplier`) | The **"one" side**: "this purchase belongs to one supplier" | `PurchaseDetail.Purchase` |
| **Collection navigation** | `ICollection<T>` | The **"many" side**: "this supplier has many purchases" | `Supplier.Purchases` |

### The relationships

```
Supplier (1) ────< Purchase (1) ────< PurchaseDetail >──── (1) Product
```

| Relationship | Type | Reference side | Collection side |
|--------------|------|----------------|-----------------|
| **Supplier → Purchase** | One-to-Many | `Purchase.Supplier` | `Supplier.Purchases` |
| **Purchase → PurchaseDetail** | One-to-Many | `PurchaseDetail.Purchase` | `Purchase.PurchaseDetails` |
| **Product → PurchaseDetail** | One-to-Many | `PurchaseDetail.Product` | `Product.PurchaseDetails` |

Each relationship now has a navigation property on **both sides** (a **bidirectional** relationship).

### The entities after the update (Illustrative)

```csharp
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // ...other properties

    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}

public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }                                   // foreign key
    // ...other properties

    public Supplier Supplier { get; set; } = null!;                       // reference navigation
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}

public class PurchaseDetail
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }                                   // foreign key
    public int ProductId { get; set; }                                    // foreign key
    // ...quantity, price, subtotal

    public Purchase Purchase { get; set; } = null!;                       // reference navigation
    public Product Product { get; set; } = null!;                         // reference navigation
}

public class Product
{
    public int Id { get; set; }
    // ...other properties

    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}
```

| Part | Why it is written this way |
|------|----------------------------|
| **Foreign key property** (`SupplierId`) | The **column** stored in the database |
| **Reference navigation** with `= null!` | The compiler is told that EF Core fills it (it is not `null` after loading) |
| **Collection navigation** with `= new List<...>()` | The collection is **never `null`**, so `Add` is safe |

### Good to know

| Point | Details |
|-------|---------|
| **Related data is not loaded automatically** | A navigation property is **empty** unless the data is loaded with **`Include`** (eager loading) or similar. See the next session's repository audit |
| **JSON cycles** | Bidirectional navigation can create a **loop** (`Supplier` → `Purchases` → `Supplier` ...) when an entity is serialized. Return **DTOs** from the API instead of the entities |
| **No schema change by itself** | When the foreign keys already exist, adding navigation properties **does not change the database** |

---

## 3. ApplicationDbContext Updated

**File:** `SalesManagement.DAL/Data/ApplicationDbContext.cs`

The **Purchase-related relationship configurations** were updated for:

| Relationship | Configured |
|--------------|-----------|
| **Supplier → Purchase** | Yes |
| **Purchase → PurchaseDetail** | Yes |
| **Product → PurchaseDetail** | Yes |

### Delete behaviors (preserved)

| Relationship | Delete behavior | Meaning |
|--------------|-----------------|---------|
| **Supplier → Purchase** | **Restrict** | A **supplier that has purchases cannot be deleted** |
| **Purchase → PurchaseDetail** | **Cascade** | Deleting a **purchase deletes its details** |
| **Product → PurchaseDetail** | **Restrict** | A **product that appears in purchase details cannot be deleted** |

**No existing foreign key delete behavior was intentionally changed.**

### Why these behaviors

| Behavior | Reason |
|----------|--------|
| **Restrict** for Supplier and Product | Purchases are **business history**. Deleting a supplier or a product must not erase or orphan that history |
| **Cascade** for PurchaseDetail | A detail line **has no meaning without its purchase**, so it is removed with it |

> In practice, a purchase that already affected **stock and the supplier ledger** is usually **cancelled** rather than physically deleted, so the cascade is a safety rule for the data, not the normal workflow.

### Configuration (Illustrative)

```csharp
modelBuilder.Entity<Purchase>(entity =>
{
    entity.HasOne(p => p.Supplier)
          .WithMany(s => s.Purchases)
          .HasForeignKey(p => p.SupplierId)
          .OnDelete(DeleteBehavior.Restrict);
});

modelBuilder.Entity<PurchaseDetail>(entity =>
{
    entity.HasOne(d => d.Purchase)
          .WithMany(p => p.PurchaseDetails)
          .HasForeignKey(d => d.PurchaseId)
          .OnDelete(DeleteBehavior.Cascade);

    entity.HasOne(d => d.Product)
          .WithMany(p => p.PurchaseDetails)
          .HasForeignKey(d => d.ProductId)
          .OnDelete(DeleteBehavior.Restrict);
});
```

**What `WithMany(s => s.Purchases)` does:** it **links the configuration to the new collection navigation**, so EF Core knows that `Supplier.Purchases` and `Purchase.Supplier` are **the two ends of the same relationship**.

---

## 4. Build Verification

| Check | Result |
|-------|--------|
| **Solution build** after the entity updates | **Completed successfully** |
| **`ApplicationDbContext` relationship configuration** | **Reviewed** |
| **Build errors** | **None reported** |

---

## 5. EF Core Migration Verification

### The command

```powershell
dotnet ef migrations has-pending-model-changes --project SalesManagement.DAL --startup-project SalesManagement.API --context ApplicationDbContext
```

| Part | Meaning |
|------|---------|
| `dotnet ef migrations has-pending-model-changes` | Checks whether the **current model differs from the last migration snapshot** |
| `--project SalesManagement.DAL` | The project that **contains the DbContext and the migrations** |
| `--startup-project SalesManagement.API` | The project that **supplies the configuration** (for example the connection string) |
| `--context ApplicationDbContext` | The **DbContext** to check |

### The result

```text
Build started...
Build succeeded.
No changes have been made to the model since the last migration.
```

**Result:** **no new migration is required** for today's changes.

### What this means

| Question | Answer |
|----------|--------|
| Did the navigation properties change the database? | **No.** The foreign keys and the delete behaviors **already existed**, so the model matches the last migration |
| Is a migration needed? | **No** |
| Is the database in step with the model? | **Yes** |

| Possible output | Meaning | Action |
|-----------------|---------|--------|
| **"No changes have been made to the model since the last migration."** | The model **matches** the last migration | Nothing to do |
| **"Changes have been made to the model since the last migration. Add a new migration."** | The model **differs** | Review the change, and add a migration (`Add-Migration`) if it is intended |

**Why this check is useful:** it **proves that the relationship configuration did not accidentally change the schema** (for example by changing a delete behavior or adding a column). It is also a good **final check** at the end of a phase.

---

## 6. Phase 01 Progress

### Completed previously

| # | Work item |
|---|-----------|
| 1 | Database and entity relationship review |
| 2 | Foreign key delete behavior verification |
| 3 | Unique index verification |
| 4 | Entity validation audit |
| 5 | DTO validation audit |
| 6 | Category and Unit controller audit |
| 7 | Product controller and service audit |
| 8 | Several repository and Unit of Work audits |

### Completed today

| # | Work item |
|---|-----------|
| 1 | **Navigation properties** added to the purchase entities |
| 2 | **Relationship configuration** reviewed and updated in `ApplicationDbContext` |
| 3 | **Build** verified |
| 4 | **EF Core pending model changes** verified (no new migration) |

---

## 7. Pending Tasks

The following tasks remain for Phase 01.

| # | Task |
|---|------|
| 1 | Complete the **`PurchaseRepository.cs`** audit and implementation review |
| 2 | Review the **remaining repository files** |
| 3 | Complete the **remaining controller validation audits** |
| 4 | Perform the necessary **API validation tests** |
| 5 | Run the **final solution build** |
| 6 | Run the **final EF Core pending model changes check** |
| 7 | Prepare the **Phase 01 Final Checklist** |

---

## 8. Next Session: Starting Point

**Next file:** `SalesManagement.DAL/Repositories/PurchaseRepository.cs`

**Review these methods:**

| Method | Purpose |
|--------|---------|
| `GetAllWithDetailsAsync()` | Get **all purchases** with their related data |
| `GetByIdWithDetailsAsync()` | Get **one purchase** with its related data |

**Goal:** verify that the related **Supplier**, **PurchaseDetails**, and **Product** data are **loaded correctly** using the navigation properties. After the repository audit, continue with the remaining Phase 01 tasks.

### How the data is loaded: `Include` and `ThenInclude`

Navigation properties are **not filled automatically**. A repository query must ask for the related data (**eager loading**).

```
Purchase
 ├── Include(Supplier)
 └── Include(PurchaseDetails)
        └── ThenInclude(Product)
```

**Expected shape (Illustrative)**
```csharp
public async Task<IEnumerable<Purchase>> GetAllWithDetailsAsync()
{
    return await _context.Purchases
        .AsNoTracking()                                   // read only
        .Include(p => p.Supplier)
        .Include(p => p.PurchaseDetails)
            .ThenInclude(d => d.Product)
        .OrderByDescending(p => p.PurchaseDate)
        .ThenByDescending(p => p.Id)
        .ToListAsync();
}

public async Task<Purchase?> GetByIdWithDetailsAsync(int id)
{
    return await _context.Purchases
        .Include(p => p.Supplier)
        .Include(p => p.PurchaseDetails)
            .ThenInclude(d => d.Product)
        .FirstOrDefaultAsync(p => p.Id == id);
}
```

### Audit checklist for the repository (Proposed)

| Check | Why it matters |
|-------|----------------|
| `Supplier` is included | Otherwise `purchase.Supplier` is `null` |
| `PurchaseDetails` is included | Otherwise the purchase lines are missing |
| `Product` is loaded through **`ThenInclude`** | Otherwise `detail.Product` is `null` (for example the product name on the invoice) |
| A **missing ID** returns `null`, and the caller handles it | Avoids a null reference error (a **404** response) |
| **`AsNoTracking()`** is used for **read-only** queries | Faster, and no unwanted tracking |
| **Tracking** is used when the loaded entity is **going to be updated** | An update needs a tracked entity (for example in the purchase update or payment flow) |
| A **stable sort order** is used for the list | Predictable results |
| **No query inside a loop** (no N+1 queries) | Related data is loaded **in one query**, not one query per purchase |
| For purchases with **many lines**, consider **`AsSplitQuery()`** | Avoids a very large single result with repeated rows |
| The **DTO mapping** does not return the entities directly | Avoids JSON cycles and exposing internal data |

**How to verify the loading (Proposed)**

| Step | How |
|------|-----|
| 1 | Call the **purchase list** and **purchase by ID** endpoints in Swagger |
| 2 | Check that the response has the **supplier name**, the **lines**, and the **product names** |
| 3 | Look at the **generated SQL** (with EF Core logging, or `ToQueryString()`) and check that the **joins** are there and there is **no repeated query per row** |
| 4 | Test **an ID that does not exist**, and an **empty database** |

---

## 9. Phase 01 Final Checklist

> **Proposed.** A checklist to close Phase 01. The status shows what the development log reports.

| # | Item | Status |
|---|------|--------|
| 1 | Database and entity relationship review | **Done** |
| 2 | Foreign key delete behavior verification | **Done** |
| 3 | Unique index verification | **Done** |
| 4 | Entity validation audit | **Done** |
| 5 | DTO validation audit | **Done** |
| 6 | Category and Unit controller audit | **Done** |
| 7 | Product controller and service audit | **Done** |
| 8 | Navigation properties and relationship configuration (purchase entities) | **Done** (23 Dec) |
| 9 | `PurchaseRepository.cs` audit | Pending (next) |
| 10 | Remaining repository and Unit of Work audits | Pending |
| 11 | Remaining controller validation audits | Pending |
| 12 | API validation tests | Pending |
| 13 | **Final solution build** | Pending |
| 14 | **Final EF Core pending model changes check** | Pending |
| 15 | Phase 01 documentation and sign-off | Pending |

```
Progress:  ████████░░░░░░░  8 of 15 items done
```

---

## Summary

- **Navigation properties** were added to **`Product`**, **`Purchase`**, **`PurchaseDetail`**, and **`Supplier`**, so related data can be reached through EF Core (`purchase.Supplier`, `supplier.Purchases`, and so on). The relationships are **Supplier → Purchase**, **Purchase → PurchaseDetail**, and **Product → PurchaseDetail**, each a **one-to-many** relationship with navigation on **both sides**.
- **`ApplicationDbContext`** was updated to configure these relationships with the **existing delete behaviors preserved**: **Restrict** (Supplier → Purchase), **Cascade** (Purchase → PurchaseDetail), and **Restrict** (Product → PurchaseDetail).
- The **solution builds successfully**, and **`dotnet ef migrations has-pending-model-changes`** reports **no changes since the last migration**, so **no new migration is needed**.
- **Phase 01** is in its **final audit**. **Next:** audit **`PurchaseRepository.cs`** (`GetAllWithDetailsAsync()` and `GetByIdWithDetailsAsync()`), checking that the **Supplier, PurchaseDetails, and Product** are loaded with `Include` and `ThenInclude`. Then finish the **remaining repository and controller audits**, the **API validation tests**, the **final build**, the **final pending model changes check**, and the **Phase 01 Final Checklist**.