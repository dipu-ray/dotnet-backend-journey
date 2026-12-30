
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.BLL.Services;
using SalesManagement.DAL.Data;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;
using SalesManagement.Tests.Infrastructure;
using Xunit;

namespace SalesManagement.Tests;

public class SupplierLedgerManualCreditTests : IntegrationTestBase
{
    private static readonly DateTime PurchaseDate =
        new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    private static readonly DateTime PaymentDate =
        new(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);

    private static readonly DateTime ReturnDate =
        new(2026, 1, 3, 9, 0, 0, DateTimeKind.Utc);

    private static readonly DateTimeOffset CreditDate =
        new(2026, 1, 2, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ManualCredit_ShouldConvertExcessIntoAdvance()
    {
        var supplierId = await SeedSupplierLedgerAsync(
            payable: 100m,
            advance: 20m);

        using var scope = Factory.Services.CreateScope();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        await CreateManualCreditAsync(
            supplierService,
            supplierId,
            150m);

        var ledger = await supplierService.GetLedgerAsync(supplierId);

        Assert.NotNull(ledger);

        Assert.Equal(0m, ledger.ClosingPayable);
        Assert.Equal(70m, ledger.ClosingAdvance);

        var credit = Assert.Single(
            ledger.Transactions,
            x => x.TransactionType == "Manual Credit");

        Assert.Equal(100m, credit.PayableDecrease);
        Assert.Equal(50m, credit.AdvanceIncrease);
        Assert.Equal(50m, credit.AdvanceBalance);
    }

    [Fact]
    public async Task ManualCredit_ShouldReducePayableWithoutCreatingAdvance()
    {
        var supplierId = await SeedSupplierLedgerAsync(
            payable: 500m,
            advance: 30m);

        using var scope = Factory.Services.CreateScope();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        await CreateManualCreditAsync(
            supplierService,
            supplierId,
            200m);

        var ledger = await supplierService.GetLedgerAsync(supplierId);

        Assert.NotNull(ledger);

        Assert.Equal(300m, ledger.ClosingPayable);
        Assert.Equal(30m, ledger.ClosingAdvance);

        var credit = Assert.Single(
            ledger.Transactions,
            x => x.TransactionType == "Manual Credit");

        Assert.Equal(200m, credit.PayableDecrease);
        Assert.Equal(0m, credit.AdvanceIncrease);
        Assert.Equal(0m, credit.AdvanceBalance);
    }

    [Fact]
    public async Task ManualCredit_ShouldCreateFullAdvanceWhenNoPayableExists()
    {
        var supplierId = await SeedSupplierLedgerAsync(
            payable: 0m,
            advance: 50m);

        using var scope = Factory.Services.CreateScope();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        await CreateManualCreditAsync(
            supplierService,
            supplierId,
            100m);

        var ledger = await supplierService.GetLedgerAsync(supplierId);

        Assert.NotNull(ledger);

        Assert.Equal(0m, ledger.ClosingPayable);
        Assert.Equal(150m, ledger.ClosingAdvance);

        var credit = Assert.Single(
            ledger.Transactions,
            x => x.TransactionType == "Manual Credit");

        Assert.Equal(0m, credit.PayableDecrease);
        Assert.Equal(100m, credit.AdvanceIncrease);
        Assert.Equal(100m, credit.AdvanceBalance);
    }

    [Fact]
    public async Task BackdatedManualCredit_ShouldApplyChronologicallyBeforeLaterPurchase()
    {
        var supplierId = await SeedSupplierLedgerAsync(
            payable: 100m,
            advance: 0m);

        await SeedPurchaseWithAdvanceAdjustmentAsync(
            supplierId,
            netAmount: 200m,
            advanceAdjustedAmount: 50m);

        using var scope = Factory.Services.CreateScope();

        var supplierService = scope.ServiceProvider
            .GetRequiredService<ISupplierService>();

        await CreateManualCreditAsync(
            supplierService,
            supplierId,
            150m);

        var ledger = await supplierService.GetLedgerAsync(supplierId);

        Assert.NotNull(ledger);

        Assert.Equal(150m, ledger.ClosingPayable);
        Assert.Equal(0m, ledger.ClosingAdvance);

        var credit = Assert.Single(
            ledger.Transactions,
            x => x.TransactionType == "Manual Credit");

        Assert.Equal(100m, credit.PayableDecrease);
        Assert.Equal(50m, credit.AdvanceIncrease);
        Assert.Equal(50m, credit.AdvanceBalance);

        var advanceAdjustment = Assert.Single(
            ledger.Transactions,
            x => x.TransactionType == "Purchase Advance Adjusted");

        Assert.Equal(50m, advanceAdjustment.AdvanceDecrease);
        Assert.Equal(0m, advanceAdjustment.AdvanceBalance);
        Assert.Equal(150m, advanceAdjustment.PayableBalance);
    }

    private async Task<int> SeedSupplierLedgerAsync(
        decimal payable,
        decimal advance)
    {
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var supplier = new Supplier
        {
            Name = "Manual Credit Integration Supplier",
            Phone = "01900000001",
            OpeningBalance = 0
        };

        context.Suppliers.Add(supplier);

        await context.SaveChangesAsync();

        if (payable > 0)
        {
            context.Purchases.Add(new Purchase
            {
                InvoiceNumber = $"PAY-{Guid.NewGuid():N}",
                SupplierId = supplier.Id,
                PurchaseDate = PurchaseDate,
                TotalAmount = payable,
                Discount = 0,
                NetAmount = payable,
                PaidAmount = 0,
                AdvanceAdjustedAmount = 0,
                Status = 1
            });
        }

        if (advance > 0)
        {
            var advancePurchase = new Purchase
            {
                InvoiceNumber = $"ADV-{Guid.NewGuid():N}",
                SupplierId = supplier.Id,
                PurchaseDate = PurchaseDate.AddDays(1),
                TotalAmount = advance,
                Discount = 0,
                NetAmount = advance,
                PaidAmount = advance,
                AdvanceAdjustedAmount = 0,
                Status = 1
            };

            context.Purchases.Add(advancePurchase);

            await context.SaveChangesAsync();

            context.PurchasePayments.Add(new PurchasePayment
            {
                PurchaseId = advancePurchase.Id,
                PaymentMethod = 1,
                Amount = advance,
                PaymentDate = PaymentDate,
                Notes = "Integration test advance purchase payment"
            });

            context.PurchaseReturns.Add(new PurchaseReturn
            {
                PurchaseId = advancePurchase.Id,
                ReturnDate = ReturnDate,
                TotalReturnAmount = advance,
                DueAdjustedAmount = 0,
                SettlementType = 2,
                ReturnReason = "Integration test supplier advance",
                Notes = "Full return amount retained as supplier credit"
            });
        }

        await context.SaveChangesAsync();

        return supplier.Id;
    }

    private async Task SeedPurchaseWithAdvanceAdjustmentAsync(
        int supplierId,
        decimal netAmount,
        decimal advanceAdjustedAmount)
    {
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        context.Purchases.Add(new Purchase
        {
            InvoiceNumber = $"BACKDATE-{Guid.NewGuid():N}",
            SupplierId = supplierId,
            PurchaseDate = new DateTime(
                2026, 1, 5, 9, 0, 0, DateTimeKind.Utc),

            TotalAmount = netAmount,
            Discount = 0,
            NetAmount = netAmount,
            PaidAmount = 0,
            AdvanceAdjustedAmount = advanceAdjustedAmount,
            Status = 1
        });

        await context.SaveChangesAsync();
    }

    private static async Task CreateManualCreditAsync(
        ISupplierService supplierService,
        int supplierId,
        decimal amount)
    {
        var result = await supplierService.CreateLedgerAdjustmentAsync(
            new CreateSupplierLedgerAdjustmentDto
            {
                SupplierId = supplierId,
                TransactionType = 2,
                Amount = amount,
                TransactionDate = CreditDate,
                ReferenceNumber = $"CREDIT-{Guid.NewGuid():N}",
                Description = "Manual credit integration test"
            });

        Assert.True(result);
    }
}
