
using System;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.BLL.Services;
using SalesManagement.DAL.Data;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;
using SalesManagement.Tests.Infrastructure;
using Xunit;

namespace SalesManagement.Tests;

public class SupplierLedgerReturnSettlementTests : IntegrationTestBase
{
    [Fact]
    public async Task FullyPaidPurchaseReturn_ShouldCreateFullSupplierAdvance()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Return Settlement Test Supplier",
            Phone = "01900000004",
            OpeningBalance = 0
        };

        var category = new Category
        {
            Name = "Return Test Category",
            IsActive = true
        };

        var unit = new Unit
        {
            Name = "Return Test Piece",
            ShortName = "rtpcs",
            IsActive = true
        };

        context.Suppliers.Add(supplier);
        context.Categories.Add(category);
        context.Units.Add(unit);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Return Settlement Test Product",
            ProductCode = "RET-SET-001",
            CategoryId = category.Id,
            UnitId = unit.Id,
            PurchasePrice = 500,
            SellingPrice = 700,
            StockQuantity = 2,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var purchase = new Purchase
        {
            InvoiceNumber = "RET-ADV-TEST-001",
            SupplierId = supplier.Id,
            PurchaseDate = new DateTime(
                2026, 1, 10, 9, 0, 0, DateTimeKind.Utc),
            TotalAmount = 1000,
            Discount = 0,
            NetAmount = 1000,
            PaidAmount = 1000,
            AdvanceAdjustedAmount = 0,
            Status = 1
        };

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        var purchaseDetail = new PurchaseDetail
        {
            PurchaseId = purchase.Id,
            ProductId = product.Id,
            Quantity = 2,
            UnitPrice = 500,
            TotalPrice = 1000
        };

        context.PurchaseDetails.Add(purchaseDetail);

        var payment = new PurchasePayment
        {
            PurchaseId = purchase.Id,
            PaymentMethod = 1,
            Amount = 1000,
            PaymentDate = new DateTime(
                2026, 1, 10, 10, 0, 0, DateTimeKind.Utc),
            Notes = "Full purchase payment"
        };

        context.PurchasePayments.Add(payment);

        await context.SaveChangesAsync();

        var purchaseService = scope.ServiceProvider
            .GetRequiredService<IPurchaseService>();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        var returnDate = new DateTimeOffset(
            2026, 1, 11, 9, 0, 0, TimeSpan.Zero);

        var request = new CreatePurchaseReturnRequestDto
        {
            PurchaseId = purchase.Id,
            ReturnDate = returnDate,
            SettlementType = 2,
            ReturnReason =
                "Testing supplier advance from fully paid purchase",
            Items =
            [
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 1,
                    Condition = 1
                }
            ]
        };

        // Act
        var result = await purchaseService.CreateReturnAsync(request);

        // Assert: Purchase Return settlement
        Assert.Equal(500m, result.TotalReturnAmount);
        Assert.Equal(0m, result.DueAdjustedAmount);
        Assert.Equal(500m, result.RemainingSettlementAmount);
        Assert.Equal(2, result.SettlementType);

        // Assert: Product stock
        var updatedProduct = await context.Products
            .FindAsync(product.Id)
            ?? throw new InvalidOperationException(
                "Product not found after purchase return.");

        Assert.Equal(1m, updatedProduct.StockQuantity);

        // Assert: Supplier Advance
        var ledger = await supplierService.GetLedgerAsync(supplier.Id)
            ?? throw new InvalidOperationException(
                "Supplier ledger was not found.");

        Assert.Equal(0m, ledger.ClosingPayable);
        Assert.Equal(500m, ledger.ClosingAdvance);

        // Assert: Supplier Credit Transaction audit
        var auditTransaction = await context.SupplierCreditTransactions
            .SingleOrDefaultAsync(t =>
                t.SupplierId == supplier.Id &&
                t.PurchaseId == purchase.Id &&
                t.TransactionType == 5)
            ?? throw new InvalidOperationException(
                "Supplier advance audit transaction was not found.");

        Assert.Equal(500m, auditTransaction.Amount);
        Assert.Equal(5, auditTransaction.TransactionType);

        // Assert: Purchase Return traceability
        Assert.Equal(result.Id, auditTransaction.PurchaseReturnId);

        // Assert: UTC transaction date
        Assert.Equal(
            returnDate.UtcDateTime,
            auditTransaction.TransactionDate);
    }


    [Fact]
    public async Task FullyPaidPurchaseReturn_ShouldCreateSupplierRefundAudit()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Refund Settlement Test Supplier",
            Phone = "01900000005",
            OpeningBalance = 0
        };

        var category = new Category
        {
            Name = "Refund Test Category",
            IsActive = true
        };

        var unit = new Unit
        {
            Name = "Refund Test Piece",
            ShortName = "rfpcs",
            IsActive = true
        };

        context.Suppliers.Add(supplier);
        context.Categories.Add(category);
        context.Units.Add(unit);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Refund Settlement Test Product",
            ProductCode = "RET-REF-001",
            CategoryId = category.Id,
            UnitId = unit.Id,
            PurchasePrice = 500,
            SellingPrice = 700,
            StockQuantity = 2,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var purchase = new Purchase
        {
            InvoiceNumber = "RET-REF-TEST-001",
            SupplierId = supplier.Id,
            PurchaseDate = new DateTime(
                2026, 1, 10, 9, 0, 0, DateTimeKind.Utc),
            TotalAmount = 1000,
            Discount = 0,
            NetAmount = 1000,
            PaidAmount = 1000,
            AdvanceAdjustedAmount = 0,
            Status = 1
        };

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        var purchaseDetail = new PurchaseDetail
        {
            PurchaseId = purchase.Id,
            ProductId = product.Id,
            Quantity = 2,
            UnitPrice = 500,
            TotalPrice = 1000
        };

        context.PurchaseDetails.Add(purchaseDetail);

        var payment = new PurchasePayment
        {
            PurchaseId = purchase.Id,
            PaymentMethod = 1,
            Amount = 1000,
            PaymentDate = new DateTime(
                2026, 1, 10, 10, 0, 0, DateTimeKind.Utc),
            Notes = "Full purchase payment"
        };

        context.PurchasePayments.Add(payment);

        await context.SaveChangesAsync();

        var purchaseService = scope.ServiceProvider
            .GetRequiredService<IPurchaseService>();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        var returnDate = new DateTimeOffset(
            2026, 1, 11, 9, 0, 0, TimeSpan.Zero);

        var request = new CreatePurchaseReturnRequestDto
        {
            PurchaseId = purchase.Id,
            ReturnDate = returnDate,
            SettlementType = 1,
            ReturnReason =
                "Testing supplier refund from fully paid purchase",
            Items =
            [
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 1,
                    Condition = 1
                }
            ]
        };

        // Act
        var result = await purchaseService.CreateReturnAsync(request);

        // Assert: Purchase Return settlement
        Assert.Equal(500m, result.TotalReturnAmount);
        Assert.Equal(0m, result.DueAdjustedAmount);
        Assert.Equal(500m, result.RemainingSettlementAmount);
        Assert.Equal(1, result.SettlementType);

        // Assert: Product stock
        var updatedProduct = await context.Products
            .FindAsync(product.Id)
            ?? throw new InvalidOperationException(
                "Product not found after purchase return.");

        Assert.Equal(1m, updatedProduct.StockQuantity);

        // Assert: Supplier Ledger
        var ledger = await supplierService.GetLedgerAsync(supplier.Id)
            ?? throw new InvalidOperationException(
                "Supplier ledger was not found.");

        Assert.Equal(0m, ledger.ClosingPayable);
        Assert.Equal(0m, ledger.ClosingAdvance);
        Assert.Equal(500m, ledger.TotalRefundReceived);

        // Assert: Supplier Credit Transaction audit
        var auditTransaction = await context.SupplierCreditTransactions
            .SingleOrDefaultAsync(t =>
                t.SupplierId == supplier.Id &&
                t.PurchaseId == purchase.Id &&
                t.TransactionType == 4)
            ?? throw new InvalidOperationException(
                "Supplier refund audit transaction was not found.");

        Assert.Equal(500m, auditTransaction.Amount);
        Assert.Equal(4, auditTransaction.TransactionType);

        // Assert: Purchase Return traceability
        Assert.Equal(result.Id, auditTransaction.PurchaseReturnId);

        // Assert: UTC transaction date
        Assert.Equal(
            returnDate.UtcDateTime,
            auditTransaction.TransactionDate);
    }


    [Fact]
    public async Task PurchaseReturn_WithDuplicateSameConditionItems_ShouldAggregateQuantity()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Duplicate Return Test Supplier",
            Phone = "01900000006",
            OpeningBalance = 0
        };

        var category = new Category
        {
            Name = "Duplicate Return Test Category",
            IsActive = true
        };

        var unit = new Unit
        {
            Name = "Duplicate Return Test Piece",
            ShortName = "drpcs",
            IsActive = true
        };

        context.Suppliers.Add(supplier);
        context.Categories.Add(category);
        context.Units.Add(unit);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Duplicate Return Test Product",
            ProductCode = "RET-DUP-001",
            CategoryId = category.Id,
            UnitId = unit.Id,
            PurchasePrice = 500,
            SellingPrice = 700,
            StockQuantity = 4,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var purchase = new Purchase
        {
            InvoiceNumber = "RET-DUP-TEST-001",
            SupplierId = supplier.Id,
            PurchaseDate = new DateTime(
                2026, 1, 10, 9, 0, 0, DateTimeKind.Utc),
            TotalAmount = 2000,
            Discount = 0,
            NetAmount = 2000,
            PaidAmount = 0,
            AdvanceAdjustedAmount = 0,
            Status = 1
        };

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        var purchaseDetail = new PurchaseDetail
        {
            PurchaseId = purchase.Id,
            ProductId = product.Id,
            Quantity = 4,
            UnitPrice = 500,
            TotalPrice = 2000
        };

        context.PurchaseDetails.Add(purchaseDetail);
        await context.SaveChangesAsync();

        var request = new CreatePurchaseReturnRequestDto
        {
            PurchaseId = purchase.Id,
            ReturnDate = new DateTimeOffset(
                2026, 1, 11, 9, 0, 0, TimeSpan.Zero),
            SettlementType = 1,
            ReturnReason =
                "Testing duplicate same-condition aggregation",
            Notes = "Two duplicate lines with same condition",
            Items =
            [
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 1,
                    Condition = 1
                },
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 1,
                    Condition = 1
                }
            ]
        };

        // Act: HTTP API request
        var response = await Client.PostAsJsonAsync(
            "/api/Purchase/return",
            request);

        // Assert: HTTP response
        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode);

        using var json = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync());

        var purchaseReturn = json.RootElement
            .GetProperty("purchaseReturn");

        // Assert: Aggregated return item
        var items = purchaseReturn.GetProperty("items");

        Assert.Equal(1, items.GetArrayLength());

        var returnedItem = items[0];

        Assert.Equal(
            purchaseDetail.Id,
            returnedItem.GetProperty("purchaseDetailId").GetInt32());

        Assert.Equal(
            2m,
            returnedItem.GetProperty("quantity").GetDecimal());

        Assert.Equal(
            500m,
            returnedItem.GetProperty("unitPrice").GetDecimal());

        Assert.Equal(
            1000m,
            purchaseReturn
                .GetProperty("totalReturnAmount")
                .GetDecimal());

        Assert.Equal(
            1000m,
            purchaseReturn
                .GetProperty("dueAdjustedAmount")
                .GetDecimal());

        // Assert: Database stock
        var updatedProduct = await context.Products
            .AsNoTracking()
            .SingleAsync(p => p.Id == product.Id);

        Assert.Equal(2m, updatedProduct.StockQuantity);

        // Assert: Database return item count and quantity
        var returnId = purchaseReturn
            .GetProperty("id")
            .GetInt32();

        var savedReturnItems = await context.PurchaseReturnDetails
            .AsNoTracking()
            .Where(r => r.PurchaseReturnId == returnId)
            .ToListAsync();

        Assert.Single(savedReturnItems);
        Assert.Equal(2m, savedReturnItems.Single().Quantity);
    }


    [Fact]
    public async Task PurchaseReturn_WithDuplicateItemsExceedingRemainingQuantity_ShouldRejectWithoutMutation()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Aggregated Over Return Test Supplier",
            Phone = "01900000007",
            OpeningBalance = 0
        };

        var category = new Category
        {
            Name = "Aggregated Over Return Test Category",
            IsActive = true
        };

        var unit = new Unit
        {
            Name = "Aggregated Over Return Test Piece",
            ShortName = "aorpcs",
            IsActive = true
        };

        context.Suppliers.Add(supplier);
        context.Categories.Add(category);
        context.Units.Add(unit);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Aggregated Over Return Test Product",
            ProductCode = "RET-AOR-001",
            CategoryId = category.Id,
            UnitId = unit.Id,
            PurchasePrice = 500,
            SellingPrice = 700,
            StockQuantity = 2,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var purchase = new Purchase
        {
            InvoiceNumber = "RET-AOR-TEST-001",
            SupplierId = supplier.Id,
            PurchaseDate = new DateTime(
                2026, 1, 10, 9, 0, 0, DateTimeKind.Utc),
            TotalAmount = 1000,
            Discount = 0,
            NetAmount = 1000,
            PaidAmount = 0,
            AdvanceAdjustedAmount = 0,
            Status = 1
        };

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        var purchaseDetail = new PurchaseDetail
        {
            PurchaseId = purchase.Id,
            ProductId = product.Id,
            Quantity = 2,
            UnitPrice = 500,
            TotalPrice = 1000
        };

        context.PurchaseDetails.Add(purchaseDetail);
        await context.SaveChangesAsync();

        // Capture initial database state
        var initialStock = product.StockQuantity;

        var initialReturnCount = await context.PurchaseReturns
            .AsNoTracking()
            .CountAsync(r => r.PurchaseId == purchase.Id);

        var request = new CreatePurchaseReturnRequestDto
        {
            PurchaseId = purchase.Id,
            ReturnDate = new DateTimeOffset(
                2026, 1, 11, 9, 0, 0, TimeSpan.Zero),
            SettlementType = 1,
            ReturnReason =
                "Testing aggregated over-return prevention",
            Notes =
                "Duplicate items exceed remaining returnable quantity",
            Items =
            [
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 2,
                    Condition = 1
                },
                new CreatePurchaseReturnItemDto
                {
                    PurchaseDetailId = purchaseDetail.Id,
                    Quantity = 1,
                    Condition = 1
                }
            ]
        };

        // Act: HTTP API request
        var response = await Client.PostAsJsonAsync(
            "/api/Purchase/return",
            request);

        // Assert: API rejects aggregated quantity 3
        Assert.Equal(
            System.Net.HttpStatusCode.BadRequest,
            response.StatusCode);

        // Assert: Product stock remains unchanged
        var updatedProduct = await context.Products
            .AsNoTracking()
            .SingleAsync(p => p.Id == product.Id);

        Assert.Equal(initialStock, updatedProduct.StockQuantity);

        // Assert: No Purchase Return was created
        var finalReturnCount = await context.PurchaseReturns
            .AsNoTracking()
            .CountAsync(r => r.PurchaseId == purchase.Id);

        Assert.Equal(initialReturnCount, finalReturnCount);

        // Assert: No Purchase Return Details were created
        // Only check details belonging to this purchase.
        var savedReturnDetails = await context.PurchaseReturnDetails
            .AsNoTracking()
            .Where(r => context.PurchaseReturns
                .Any(pr =>
                    pr.Id == r.PurchaseReturnId &&
                    pr.PurchaseId == purchase.Id))
            .ToListAsync();

        Assert.Empty(savedReturnDetails);
    }
}
