
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;
using SalesManagement.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace SalesManagement.Tests.Integration;

public class InventoryConcurrencyTests : IntegrationTestBase
{
    // Test 1: Concurrent Stock In must not lose any stock update.
    [Fact]
    public async Task Two_Concurrent_StockIns_Should_Not_Lose_Stock_Updates()
    {
        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        await SetProductStockAsync(productId, 10);

        var stockIn1Task = Client.PostAsJsonAsync(
            "/api/Inventory/stock-in",
            new
            {
                productId,
                quantity = 5,
                remarks = "Concurrent stock-in test 1"
            });

        var stockIn2Task = Client.PostAsJsonAsync(
            "/api/Inventory/stock-in",
            new
            {
                productId,
                quantity = 7,
                remarks = "Concurrent stock-in test 2"
            });

        var responses = await Task.WhenAll(
            stockIn1Task,
            stockIn2Task);

        Assert.All(
            responses,
            response =>
                Assert.Equal(
                    HttpStatusCode.OK,
                    response.StatusCode));

        using var scope = Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var product = await db.Products
            .AsNoTracking()
            .FirstAsync(p => p.Id == productId);

        Assert.Equal(22m, product.StockQuantity);

        var transactions = await db.InventoryTransactions
            .Where(t =>
                t.ProductId == productId &&
                t.TransactionType == InventoryTransactionType.StockIn)
            .OrderBy(t => t.Id)
            .ToListAsync();

        Assert.Equal(2, transactions.Count);

        Assert.Equal(10m, transactions[0].PreviousStock);
        Assert.Equal(
            transactions[0].NewStock,
            transactions[1].PreviousStock);

        Assert.Equal(22m, transactions[1].NewStock);
    }

    // Test 2: Concurrent Stock Out must not create negative stock.
    [Fact]
    public async Task Two_Concurrent_StockOuts_Should_Not_Create_Negative_Stock()
    {
        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        await SetProductStockAsync(productId, 10);

        var stockOut1Task = Client.PostAsJsonAsync(
            "/api/Inventory/stock-out",
            new
            {
                productId,
                quantity = 7,
                remarks = "Concurrent stock-out test 1"
            });

        var stockOut2Task = Client.PostAsJsonAsync(
            "/api/Inventory/stock-out",
            new
            {
                productId,
                quantity = 6,
                remarks = "Concurrent stock-out test 2"
            });

        var responses = await Task.WhenAll(
            stockOut1Task,
            stockOut2Task);

        var successCount = responses.Count(
            r => r.StatusCode == HttpStatusCode.OK);

        var failureCount = responses.Count(
            r => r.StatusCode == HttpStatusCode.BadRequest);

        Assert.Equal(1, successCount);
        Assert.Equal(1, failureCount);

        using var scope = Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var product = await db.Products
            .AsNoTracking()
            .FirstAsync(p => p.Id == productId);

        Assert.True(
            product.StockQuantity >= 0,
            $"Stock cannot be negative. Actual: {product.StockQuantity}");

        Assert.Contains(
            product.StockQuantity,
            new[] { 3m, 4m });

        var transactions = await db.InventoryTransactions
            .Where(t =>
                t.ProductId == productId &&
                t.TransactionType == InventoryTransactionType.StockOut)
            .ToListAsync();

        Assert.Single(transactions);

        Assert.Equal(10m, transactions[0].PreviousStock);
        Assert.Equal(
            product.StockQuantity,
            transactions[0].NewStock);
    }

    // Test 3: Concurrent Adjustments must preserve ledger consistency.
    [Fact]
    public async Task Two_Concurrent_Adjustments_Should_Preserve_Ledger_Consistency()
    {
        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        await SetProductStockAsync(productId, 10);

        var adjustment1Task = Client.PostAsJsonAsync(
            "/api/Inventory/adjust",
            new
            {
                productId,
                quantity = 20,
                remarks = "Concurrent adjustment test 1"
            });

        var adjustment2Task = Client.PostAsJsonAsync(
            "/api/Inventory/adjust",
            new
            {
                productId,
                quantity = 30,
                remarks = "Concurrent adjustment test 2"
            });

        var responses = await Task.WhenAll(
            adjustment1Task,
            adjustment2Task);

        Assert.All(
            responses,
            response =>
                Assert.Equal(
                    HttpStatusCode.OK,
                    response.StatusCode));

        using var scope = Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var product = await db.Products
            .AsNoTracking()
            .FirstAsync(p => p.Id == productId);

        var transactions = await db.InventoryTransactions
            .Where(t =>
                t.ProductId == productId &&
                t.TransactionType == InventoryTransactionType.Adjustment)
            .OrderBy(t => t.Id)
            .ToListAsync();

        Assert.Equal(2, transactions.Count);

        // First adjustment starts from stock 10.
        Assert.Equal(10m, transactions[0].PreviousStock);

        // Second adjustment must start from the first adjustment's result.
        Assert.Equal(
            transactions[0].NewStock,
            transactions[1].PreviousStock);

        // Final stock must match the last ledger entry.
        Assert.Equal(
            transactions[1].NewStock,
            product.StockQuantity);

        Assert.Contains(
            product.StockQuantity,
            new[] { 20m, 30m });
    }

    // Helper: Set a known initial stock for each test.
    private async Task SetProductStockAsync(
        int productId,
        decimal stockQuantity)
    {
        using var scope = Factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var product = await db.Products
            .FirstAsync(p => p.Id == productId);

        product.StockQuantity = stockQuantity;

        await db.SaveChangesAsync();
    }
}
