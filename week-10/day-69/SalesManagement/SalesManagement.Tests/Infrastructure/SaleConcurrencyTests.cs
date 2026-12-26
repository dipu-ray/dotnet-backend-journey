
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.DAL.Data;
using SalesManagement.Tests.Infrastructure;
using Xunit;

namespace SalesManagement.Tests.Integration;

public class SaleConcurrencyTests : IntegrationTestBase
{
    // Test 1: Concurrent Payment vs Delete.
    [Fact]
    public async Task Payment_And_Delete_Concurrent_Only_One_Should_Succeed()
    {
        // Arrange: Create test customer.
        var customerId =
            await IntegrationTestData.CreateCustomerAsync(Factory);

        // Arrange: Create test product.
        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        // Arrange: Create test sale.
        var saleId =
            await IntegrationTestData.CreateSaleAsync(
                Factory,
                customerId,
                productId);

        // Act: Send Payment and Delete requests concurrently.
        var paymentTask = Client.PostAsJsonAsync(
            $"/api/Sales/{saleId}/payment",
            new
            {
                amount = 100,
                paymentMethod = 1,
                notes = "Concurrent integration test payment"
            });

        var deleteTask = Client.DeleteAsync(
            $"/api/Sales/{saleId}");

        var responses = await Task.WhenAll(
            paymentTask,
            deleteTask);

        var paymentResponse = responses[0];
        var deleteResponse = responses[1];

        // Assert: Both operations must not succeed.
        var paymentSucceeded =
            paymentResponse.StatusCode == HttpStatusCode.OK;

        var deleteSucceeded =
            deleteResponse.StatusCode == HttpStatusCode.OK;

        Assert.False(
            paymentSucceeded && deleteSucceeded,
            "Payment and Delete must not both succeed.");

        // Expected outcomes:
        // 1. Payment succeeds, Delete returns Conflict.
        // 2. Delete succeeds, Payment returns NotFound.
        var validOutcome =
            (paymentResponse.StatusCode == HttpStatusCode.OK &&
             deleteResponse.StatusCode == HttpStatusCode.Conflict)
            ||
            (deleteResponse.StatusCode == HttpStatusCode.OK &&
             paymentResponse.StatusCode == HttpStatusCode.NotFound);

        Assert.True(
            validOutcome,
            $"Unexpected result. Payment: {paymentResponse.StatusCode}, " +
            $"Delete: {deleteResponse.StatusCode}");
    }

    // Test 2: Two concurrent payments must not exceed sale due.
    [Fact]
    public async Task Two_Concurrent_Payments_Should_Not_Exceed_Sale_Due()
    {
        // Arrange: Create test customer.
        var customerId =
            await IntegrationTestData.CreateCustomerAsync(Factory);

        // Arrange: Create test product.
        var productId =
            await IntegrationTestData.CreateProductAsync(Factory);

        // Arrange: Create test sale.
        var saleId =
            await IntegrationTestData.CreateSaleAsync(
                Factory,
                customerId,
                productId);

        // Sale total = 2 x 500 = 1000.
        // Payment requests = 700 and 500.
        // Combined payment = 1200, which exceeds the sale total.

        // Act: Send both payment requests concurrently.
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

        // Assert: Exactly one payment should succeed.
        var successCount = responses.Count(
            response => response.StatusCode == HttpStatusCode.OK);

        var failureCount = responses.Count(
            response => response.StatusCode == HttpStatusCode.BadRequest);

        Assert.Equal(1, successCount);
        Assert.Equal(1, failureCount);

        // Verify final payment and due amounts from database.
        using var scope = Factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var sale = await dbContext.Sales
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == saleId);

        Assert.NotNull(sale);

        // Either 700 or 500 can win the database lock.
        Assert.Contains(
            sale.PaidAmount,
            new[] { 700m, 500m });

        // Due amount must never be negative.
        var dueAmount = sale.NetAmount - sale.PaidAmount;

        Assert.True(
            dueAmount >= 0,
            $"Sale due cannot be negative. Actual due: {dueAmount}");

        // Verify that the successful payment is correctly recorded.
        Assert.Equal(
            sale.PaidAmount,
            await dbContext.SalePayments
                .Where(p => p.SaleId == saleId)
                .SumAsync(p => p.Amount));
    }
}
