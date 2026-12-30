
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.BLL.Services;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;
using SalesManagement.Tests.Infrastructure;
using Xunit;

namespace SalesManagement.Tests;

public class SupplierLedgerOrderingTests : IntegrationTestBase
{
    private static readonly DateTime SharedTransactionDate =
        new(2026, 1, 10, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task SameTimestampPurchases_ShouldBeOrderedBySourceId()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Ledger Ordering Test Supplier",
            Phone = "01900000002",
            OpeningBalance = 0
        };

        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();

        var purchaseA = CreatePurchase(
            "ORDER-TEST-A",
            supplier.Id,
            100m);

        var purchaseB = CreatePurchase(
            "ORDER-TEST-B",
            supplier.Id,
            200m);

        var purchaseC = CreatePurchase(
            "ORDER-TEST-C",
            supplier.Id,
            300m);

        // Insert A -> B -> C
        context.Purchases.AddRange(
            purchaseA,
            purchaseB,
            purchaseC);

        await context.SaveChangesAsync();

        Assert.True(purchaseA.Id < purchaseB.Id);
        Assert.True(purchaseB.Id < purchaseC.Id);

        // Act
        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        var ledger = await supplierService.GetLedgerAsync(
            supplier.Id);

        // Assert
        Assert.NotNull(ledger);

        var entries = ledger.Transactions
            .Where(x =>
                x.TransactionType == "Purchase" &&
                x.TransactionDate == SharedTransactionDate)
            .ToList();

        Assert.Collection(
            entries,
            first =>
            {
                Assert.Equal("ORDER-TEST-A", first.ReferenceNumber);
                Assert.Equal(100m, first.PayableIncrease);
                Assert.Equal(100m, first.PayableBalance);
            },
            second =>
            {
                Assert.Equal("ORDER-TEST-B", second.ReferenceNumber);
                Assert.Equal(200m, second.PayableIncrease);
                Assert.Equal(300m, second.PayableBalance);
            },
            third =>
            {
                Assert.Equal("ORDER-TEST-C", third.ReferenceNumber);
                Assert.Equal(300m, third.PayableIncrease);
                Assert.Equal(600m, third.PayableBalance);
            });

        Assert.Equal(600m, ledger.ClosingPayable);
        Assert.Equal(0m, ledger.ClosingAdvance);
    }

    [Fact]
    public async Task SameTimestampPurchases_ShouldBeOrderedBySourceId_WhenInsertedInReverseOrder()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Reverse Ledger Ordering Supplier",
            Phone = "01900000003",
            OpeningBalance = 0
        };

        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();

        var purchaseC = CreatePurchase(
            "REVERSE-TEST-C",
            supplier.Id,
            300m);

        var purchaseB = CreatePurchase(
            "REVERSE-TEST-B",
            supplier.Id,
            200m);

        var purchaseA = CreatePurchase(
            "REVERSE-TEST-A",
            supplier.Id,
            100m);

        // Insert C -> B -> A
        context.Purchases.AddRange(
            purchaseC,
            purchaseB,
            purchaseA);

        await context.SaveChangesAsync();

        // Confirm generated SourceId order.
        Assert.True(purchaseC.Id < purchaseB.Id);
        Assert.True(purchaseB.Id < purchaseA.Id);

        // Act
        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        var ledger = await supplierService.GetLedgerAsync(
            supplier.Id);

        // Assert
        Assert.NotNull(ledger);

        var entries = ledger.Transactions
            .Where(x =>
                x.TransactionType == "Purchase" &&
                x.TransactionDate == SharedTransactionDate)
            .ToList();

        Assert.Collection(
            entries,
            first =>
            {
                Assert.Equal("REVERSE-TEST-C", first.ReferenceNumber);
                Assert.Equal(300m, first.PayableIncrease);
                Assert.Equal(300m, first.PayableBalance);
            },
            second =>
            {
                Assert.Equal("REVERSE-TEST-B", second.ReferenceNumber);
                Assert.Equal(200m, second.PayableIncrease);
                Assert.Equal(500m, second.PayableBalance);
            },
            third =>
            {
                Assert.Equal("REVERSE-TEST-A", third.ReferenceNumber);
                Assert.Equal(100m, third.PayableIncrease);
                Assert.Equal(600m, third.PayableBalance);
            });

        Assert.Equal(600m, ledger.ClosingPayable);
        Assert.Equal(0m, ledger.ClosingAdvance);
    }

    private static Purchase CreatePurchase(
        string invoiceNumber,
        int supplierId,
        decimal amount)
    {
        return new Purchase
        {
            InvoiceNumber = invoiceNumber,
            SupplierId = supplierId,
            PurchaseDate = SharedTransactionDate,
            TotalAmount = amount,
            Discount = 0,
            NetAmount = amount,
            PaidAmount = 0,
            AdvanceAdjustedAmount = 0,
            Status = 1
        };
    }
}
