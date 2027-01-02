
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;
using SalesManagement.Tests.Infrastructure;
using Xunit;

namespace SalesManagement.Tests.Integration;

public class SaleConcurrencyTests : IntegrationTestBase
{
    // Test 1: Concurrent Payment vs Cancellation.
    [Fact]
    public async Task Payment_And_Cancellation_Concurrent_Only_One_Should_Succeed()
    {
        var customerId =
            await IntegrationTestData.CreateCustomerAsync(Factory);

        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        var saleId =
            await IntegrationTestData.CreateSaleAsync(
                Factory,
                customerId,
                productId);

        var paymentTask = Client.PostAsJsonAsync(
            $"/api/Sales/{saleId}/payment",
            new
            {
                amount = 100,
                paymentMethod = 1,
                notes = "Concurrent integration test payment"
            });

        var cancellationTask = Client.PostAsJsonAsync(
            $"/api/Sales/{saleId}/cancel",
            new
            {
                settlementType = 4,
                cancellationFee = 0,
                refundPaymentMethod = (int?)null,
                reason = "Concurrent cancellation integration test"
            });

        var responses = await Task.WhenAll(
            paymentTask,
            cancellationTask);

        var paymentResponse = responses[0];
        var cancellationResponse = responses[1];

        var paymentSucceeded =
            paymentResponse.StatusCode == HttpStatusCode.OK;

        var cancellationSucceeded =
            cancellationResponse.StatusCode == HttpStatusCode.OK;

        Assert.False(
            paymentSucceeded && cancellationSucceeded,
            "Payment and Cancellation must not both succeed.");

        var validOutcome =
            (paymentResponse.StatusCode == HttpStatusCode.OK &&
             cancellationResponse.StatusCode == HttpStatusCode.Conflict)
            ||
            (cancellationResponse.StatusCode == HttpStatusCode.OK &&
             paymentResponse.StatusCode == HttpStatusCode.BadRequest);

        Assert.True(
            validOutcome,
            $"Unexpected result. Payment: {paymentResponse.StatusCode}, " +
            $"Cancellation: {cancellationResponse.StatusCode}");
    }

    // Test 2: Two concurrent payments must not exceed sale due.
    [Fact]
    public async Task Two_Concurrent_Payments_Should_Not_Exceed_Sale_Due()
    {
        var customerId =
            await IntegrationTestData.CreateCustomerAsync(Factory);

        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        var saleId =
            await IntegrationTestData.CreateSaleAsync(
                Factory,
                customerId,
                productId);

        var payment1Task = Client.PostAsJsonAsync(
            $"/api/Sales/{saleId}/payment",
            new
            {
                amount = 700,
                paymentMethod = 1,
                notes = "Concurrent payment test 1"
            });

        var payment2Task = Client.PostAsJsonAsync(
            $"/api/Sales/{saleId}/payment",
            new
            {
                amount = 500,
                paymentMethod = 1,
                notes = "Concurrent payment test 2"
            });

        var responses = await Task.WhenAll(
            payment1Task,
            payment2Task);

        var successCount = responses.Count(
            response => response.StatusCode == HttpStatusCode.OK);

        var failureCount = responses.Count(
            response => response.StatusCode == HttpStatusCode.BadRequest);

        Assert.Equal(1, successCount);
        Assert.Equal(1, failureCount);

        using var scope = Factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var sale = await dbContext.Sales
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == saleId);

        Assert.NotNull(sale);

        Assert.Contains(
            sale.PaidAmount,
            new[] { 700m, 500m });

        var dueAmount = sale.NetAmount - sale.PaidAmount;

        Assert.True(
            dueAmount >= 0,
            $"Sale due cannot be negative. Actual due: {dueAmount}");

        Assert.Equal(
            sale.PaidAmount,
            await dbContext.SalePayments
                .Where(p => p.SaleId == saleId)
                .SumAsync(p => p.Amount));
    }

    // Test 3: Concurrent sales must not oversell product stock.
    [Fact]
    public async Task Two_Concurrent_Sales_Should_Not_Oversell_Stock()
    {
        // Arrange: Create test customer and product.
        var customerId =
            await IntegrationTestData.CreateCustomerAsync(Factory);

        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        // Set product stock to exactly 10.
        using (var scope = Factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var product = await dbContext.Products
                .FirstAsync(p => p.Id == productId);

            product.StockQuantity = 10;

            await dbContext.SaveChangesAsync();
        }

        var invoiceA = $"IT-STOCK-A-{Guid.NewGuid():N}";
        var invoiceB = $"IT-STOCK-B-{Guid.NewGuid():N}";

        // Act: Two sales request 7 and 6 units concurrently.
        var saleATask = Client.PostAsJsonAsync(
            "/api/Sales",
            new
            {
                invoiceNumber = invoiceA,
                customerId,
                discount = 0,
                notes = "Concurrent stock test A",
                items = new[]
                {
                    new
                    {
                        productId,
                        quantity = 7,
                        unitPrice = 500
                    }
                }
            });

        var saleBTask = Client.PostAsJsonAsync(
            "/api/Sales",
            new
            {
                invoiceNumber = invoiceB,
                customerId,
                discount = 0,
                notes = "Concurrent stock test B",
                items = new[]
                {
                    new
                    {
                        productId,
                        quantity = 6,
                        unitPrice = 500
                    }
                }
            });

        var responses = await Task.WhenAll(
            saleATask,
            saleBTask);

        // Assert: Exactly one sale should succeed.
        var successCount = responses.Count(
            r => r.StatusCode == HttpStatusCode.Created);

        var failureCount = responses.Count(
            r => r.StatusCode == HttpStatusCode.BadRequest);

        Assert.Equal(1, successCount);
        Assert.Equal(1, failureCount);

        // Identify which sale succeeded.
        var successfulIndex = Array.FindIndex(
            responses,
            r => r.StatusCode == HttpStatusCode.Created);

        Assert.NotEqual(-1, successfulIndex);

        var expectedQuantity =
            successfulIndex == 0 ? 7m : 6m;

        var expectedStock =
            10m - expectedQuantity;

        // Verify final database stock and ledger.
        using var verifyScope =
            Factory.Services.CreateScope();

        var verifyDb = verifyScope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var finalProduct = await verifyDb.Products
            .AsNoTracking()
            .FirstAsync(p => p.Id == productId);

        Assert.Equal(
            expectedStock,
            finalProduct.StockQuantity);

        var salesCount = await verifyDb.Sales
            .CountAsync(s =>
                s.InvoiceNumber == invoiceA ||
                s.InvoiceNumber == invoiceB);

        Assert.Equal(1, salesCount);

        // Exactly one Sale inventory transaction is expected.
        var saleTransactions = await verifyDb.InventoryTransactions
            .Where(t =>
                t.ProductId == productId &&
                t.TransactionType == InventoryTransactionType.Sale)
            .ToListAsync();

        Assert.Single(saleTransactions);

        Assert.Equal(
            -expectedQuantity,
            saleTransactions[0].QuantityChange);

        Assert.Equal(
            10m,
            saleTransactions[0].PreviousStock);

        Assert.Equal(
            expectedStock,
            saleTransactions[0].NewStock);
    }
}
