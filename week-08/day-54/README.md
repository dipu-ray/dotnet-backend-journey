# Sales Management Software – Learning Documentation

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

The job of the Product Management Module is to create, update, and manage products in the software.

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

### Product Variant

A product can have multiple colors and sizes.

Example:

Product: T-Shirt

| Variant | Color | Size |
|---|---|---|
| 1 | Red | M |
| 2 | Red | L |
| 3 | Blue | M |
| 4 | Blue | L |

For this reason, Product and ProductVariant can be separate models.

**Relationship:** One Product → Many ProductVariants

Each variant can have its own stock.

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

Categories are used to place products into separate groups.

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

**Relationship:** One Category → Many Products

---

# 5. Customer Management Module

Customer Management is used to store the customers' information.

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

**Relationship:** One Customer → Many Sales

---

# 6. Supplier Management Module

A supplier is the party from whom the business purchases products.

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

The job of the Purchase Module is to purchase products from suppliers.

A purchase can contain multiple products. So Purchase and PurchaseDetail will be separate models.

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

### Stock Receiving Logic

Stock does not increase just because a purchase order is created. Stock increases when the products are actually received.

Example:

- Ordered Quantity = 20
- Received Quantity = 15
- Stock Increase = 15
- Remaining Quantity = 5
- Status = Partially Received

When the remaining 5 are received, the status will be Completed.

---

# 8. Sales Management Module

The Sales Module is used to sell products to customers.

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

### Stock Validation

Before making a sale, check whether the available stock is sufficient.

```csharp
if (availableStock < requestedQuantity)
{
    throw new Exception("Insufficient Stock");
}
```

If the stock is sufficient, the sale is processed and the stock decreases.

The sale and the stock update must be done within the same database transaction.

### Historical Sale Price

The price at the time of the sale must be stored in the UnitPrice of SaleDetail.

Example:

- Current Product Price = 600
- Previous Sale Price = 500

The UnitPrice of the earlier sale will remain 500.

---

# 9. Payment Management Module

The job of the Payment Module is to receive payments from customers or make payments to suppliers.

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

### Payment Calculation

Due Amount = Total Amount - Paid Amount

Example:

- Total Amount = 1000
- Paid Amount = 600
- Due Amount = 400

When the customer pays the 400 later, the previous due becomes fully paid.

### Important Concept

To pay a customer's previous due, a new sale does not need to be created.

The history of every payment must be stored separately.

For purchases, a separate model such as PurchasePayment can be used to make payments to the supplier.

---

# 10. Sales Return Module

When a customer returns a product, a Sales Return must be processed.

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

### Return Quantity Validation

Example:

- Purchased Quantity = 5
- Already Returned = 2
- Maximum Returnable = 3

If the customer wants to return 4, it must be rejected.

Formula:

Maximum Returnable = Purchased Quantity - Already Returned Quantity

---

# 11. Product Booking Module

Booking means temporarily reserving some products for a customer.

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

### Stock Calculation

Available Stock = Total Stock - Reserved Stock

Example:

- Total Stock = 10
- Reserved Stock = 3
- Available Stock = 7

The customer can buy at most 7 products.

### Booking Expiry Logic

When a booking expires:

- Booking Status = Expired
- Reserved Quantity decreases
- Available Stock increases

A booking does not reduce the physical stock. Only the available stock decreases.

---

# 12. Stock Management Module

Stock Management handles the product's Stock In, Stock Out, and Current Stock.

### Possible Models

- Stock
- StockTransaction

### Stock Transaction Example

| Transaction | Quantity | Stock Effect |
|---|---:|---|
| Purchase Receive | 20 | +20 |
| Sales | 5 | -5 |
| Sales Return | 2 | +2 |
| Stock Adjustment | 3 | Depends on adjustment |

### Business Logic

- Stock increases when a Purchase is received.
- Stock decreases when a Sale is made.
- Stock increases when a Sales Return is made.
- Stock is corrected when a Stock Adjustment is made.
- Reserved Stock changes when a Booking is made.

---

# 13. Reports Module

The job of the Reports Module is to retrieve the required information from the various tables in the database.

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

**Important:** Total Sales and Actual Payment Received are not the same thing.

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

---

# 17. Next Learning Plan

In the next step, I will learn each module separately and in detail.

For each module, I will practice the following:

1. Required Models
2. The Properties of each Model
3. Database Relationships
4. Create, Edit, List, and Details Forms
5. Business Logic
6. Validation
7. Backend API
8. Database Design
9. Real-world Workflow
10. Practical C# Coding

### Starting Module: Product Management

In the next lesson, I will start with the Product Management Module.

Goal: to be able to design and implement, by myself, the Product Management Module of a real-world Sales Management Software.