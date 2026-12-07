# Sales Management Software – Upskilling

**Date:** 7 December 2026

## Table of Contents
- [1. Learning Objective](#1-learning-objective)
- [2. Sales Management Software – Basic Overview](#2-sales-management-software--basic-overview)
- [3. Product Management Module](#3-product-management-module)
- [4. Category Management Module](#4-category-management-module)
- [5. Customer Management Module](#5-customer-management-module)
- [6. Supplier Management Module](#6-supplier-management-module)
- [7. Purchase Management Module](#7-purchase-management-module)
- [8. Sales Management Module](#8-sales-management-module)
- [9. Payment Management Module](#9-payment-management-module)
- [10. Sales Return Module](#10-sales-return-module)
- [11. Product Booking Module](#11-product-booking-module)
- [12. Stock Management Module](#12-stock-management-module)
- [13. Reports Module](#13-reports-module)
- [14. Important Relationships](#14-important-relationships)
- [15. Important Business Logic Formulas](#15-important-business-logic-formulas)
- [16. What I Have Learned So Far](#16-what-i-have-learned-so-far)

## 1. Learning Objective

My goal is to understand how a complete Sales Management Software works, and to learn, as a Backend Developer, to build its Models, Forms, Business Logic, Database Relationships, and APIs by myself.

This documentation organizes the topics I have learned and practiced so far.

---

## 2. Sales Management Software – Basic Overview

A Sales Management Software usually handles the following tasks:

- Product Management
- Category Management
- Customer Management
- Supplier Management
- Purchase Management
- Sales Management
- Payment Management
- Sales Return
- Product Booking
- Stock Management
- Reports

Each module mainly has three important parts:

1. **Model:** What data will be stored in the database.
2. **Form:** How the user will enter or update the data.
3. **Business Logic:** What operations the software performs on the data internally.

---

# 3. Product Management Module

### Product Model

```csharp
public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public string Barcode { get; set; }
    public bool IsActive { get; set; }
}
```

### Product Form

- Product Name
- Category
- Brand
- Sale Price
- Purchase Price
- Barcode
- Color
- Size

### Business Logic

- Product Name validation
- Duplicate Product check
- Price validation
- Creating Product Variants
- Activating or deactivating a Product

---

# 4. Category Management Module

### Category Model

```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
}
```

### Category Form

- Category Name
- IsActive

### Business Logic

- Category Name cannot be empty.
- A duplicate Category cannot be created.
- A Category can have multiple Products.

---

# 5. Customer Management Module

### Customer Model

```csharp
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
}
```

### Customer Form

- Customer Name
- Phone
- Address

### Business Logic

- Customer Name validation
- Phone validation
- Viewing the customer's Previous Due
- Viewing the customer's Sales History

---

# 6. Supplier Management Module

### Supplier Model

```csharp
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
}
```

### Supplier Form

- Supplier Name
- Email
- Phone
- Address

### Business Logic

- Supplier Information validation
- Viewing the supplier's Purchase History
- Viewing the supplier's Due Amount

---

# 7. Purchase Management Module

### Purchase Model

```csharp
public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DueAmount { get; set; }
}
```

### PurchaseDetail Model

```csharp
public class PurchaseDetail
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public int ProductVariantId { get; set; }
    public decimal Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SubTotal { get; set; }
}
```

### Purchase Form

- Supplier
- Product
- Color
- Size
- Quantity
- Purchase Price
- Total Amount
- Paid Amount

### Business Logic

**Purchase Calculation:**

Quantity × Purchase Price = SubTotal

Example:

20 × 300 = 6000

If the Paid Amount is 4000:

Due Amount = 6000 - 4000 = 2000

---

# 8. Sales Management Module

### Sale Model

```csharp
public class Sale
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
}
```

### SaleDetail Model

```csharp
public class SaleDetail
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
}
```

### Sales Form

- Customer
- Product
- Color
- Size
- Quantity
- Sale Price
- Discount
- Total Amount
- Paid Amount

### Business Logic

**Sales Calculation:**

Quantity × Sale Price = SubTotal

Example:

2 × 500 = 1000

Discount = 100

Final Amount = 1000 - 100 = 900

---

# 9. Payment Management Module

### Payment Model

```csharp
public class Payment
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}
```

---

# 10. Sales Return Module

### SaleReturn Model

```csharp
public class SaleReturn
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public DateTime ReturnDate { get; set; }
    public decimal TotalReturnAmount { get; set; }
}
```

### SaleReturnDetail Model

```csharp
public class SaleReturnDetail
{
    public int Id { get; set; }
    public int SaleReturnId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

### Business Logic

- A Return record is created.
- Stock increases according to the returned quantity.
- The customer must be given a Refund or an Account Adjustment.
- A Return must always be linked to the original Sale.

---

# 11. Product Booking Module

### ProductBooking Model

```csharp
public class ProductBooking
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int ProductVariantId { get; set; }
    public decimal Quantity { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; }
}
```

---

# 12. Stock Management Module

### Business Logic

- Stock increases when a Purchase is received.
- Stock decreases when a Sale is made.
- Stock increases when a Sales Return is made.
- Stock is corrected when a Stock Adjustment is made.
- Reserved Stock changes when a Booking is made.

---

# 13. Reports Module

### Total Sales Report

Source: Sale

Calculation:

```sql
SELECT SUM(TotalAmount)
FROM Sale;
```

### Actual Payment Received Report

Source: Payment

Calculation:

```sql
SELECT SUM(Amount)
FROM Payment;
```

### Current Stock Report

Source: Stock or ProductVariant, depending on the database design.

### Best Selling Product Report

Source: SaleDetail

```sql
SELECT
    ProductId,
    SUM(Quantity) AS TotalSold
FROM SaleDetail
GROUP BY ProductId
ORDER BY TotalSold DESC;
```

---

# 14. Important Relationships

| Main Model | Related Model | Relationship |
|---|---|---|
| Category | Product | One-to-Many |
| Product | ProductVariant | One-to-Many |
| Customer | Sale | One-to-Many |
| Sale | SaleDetail | One-to-Many |
| Supplier | Purchase | One-to-Many |
| Purchase | PurchaseDetail | One-to-Many |
| Sale | Payment | One-to-Many |
| Sale | SaleReturn | One-to-Many |
| SaleReturn | SaleReturnDetail | One-to-Many |
| Customer | ProductBooking | One-to-Many |

---

# 15. Important Business Logic Formulas

| Concept | Formula |
|---|---|
| Sales SubTotal | Quantity × Sale Price |
| Purchase SubTotal | Quantity × Purchase Price |
| Sales Total | Sum of SaleDetails - Discount |
| Customer Due | Total Amount - Paid Amount |
| Supplier Due | Purchase Total - Paid Amount |
| Available Stock | Total Stock - Reserved Stock |
| Returnable Quantity | Purchased Quantity - Already Returned |

---

# 16. What I Have Learned So Far

So far, I have understood the following:

- The basic structure of a complete Sales Software.
- The role of Model, Form, and Business Logic.
- The difference between Product and ProductVariant.
- One-to-Many Relationship.
- The reason for keeping Sale and SaleDetail separate.
- The reason for keeping Purchase and PurchaseDetail separate.
- The need to store the Historical Sale Price.
- Stock Validation and Stock Update.
- The difference between Total Sales and Actual Payment.
- The difference between Customer Due and Supplier Due.
- Partial Payment Management.
- Sales Return and Return Quantity Validation.
- Product Booking and Reserved Stock.
- Purchase Receiving and Partial Receiving.
- Which model to take the data from for each report.