
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.Tests.Infrastructure;

public static class IntegrationTestData
{
    // Create a test customer.
    public static async Task<int> CreateCustomerAsync(
        CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var customer = new Customer
        {
            Name = "Integration Test Customer",
            Phone = "01900000001",
            Email = "integration@test.com",
            Address = "Integration Test Address",
            OpeningBalance = 0
        };

        dbContext.Customers.Add(customer);

        await dbContext.SaveChangesAsync();

        return customer.Id;
    }

    // Create a test product.
    public static async Task<int> CreateProductAsync(
        CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var categoryExists = await dbContext.Categories
            .AnyAsync(c => c.Id == 1);

        var unitExists = await dbContext.Units
            .AnyAsync(u => u.Id == 1);

        if (!categoryExists || !unitExists)
        {
            throw new InvalidOperationException(
                "Required Category or Unit seed data was not found.");
        }

        var product = new Product
        {
            Name = "Integration Test Product",
            ProductCode = $"IT-{Guid.NewGuid():N}",
            CategoryId = 1,
            UnitId = 1,
            PurchasePrice = 400,
            SellingPrice = 500,
            StockQuantity = 100,
            Description = "Product for integration testing",
            IsActive = true
        };

        dbContext.Products.Add(product);

        await dbContext.SaveChangesAsync();

        return product.Id;
    }

    // Create a test sale with sale details and stock deduction.
    public static async Task<int> CreateSaleAsync(
        CustomWebApplicationFactory factory,
        int customerId,
        int productId)
    {
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            throw new InvalidOperationException(
                "Test product was not found.");
        }

        var customerExists = await dbContext.Customers
            .AnyAsync(c => c.Id == customerId);

        if (!customerExists)
        {
            throw new InvalidOperationException(
                "Test customer was not found.");
        }

        const decimal quantity = 2m;

        var unitPrice = product.SellingPrice;
        var totalAmount = quantity * unitPrice;

        var sale = new Sale
        {
            InvoiceNumber = $"IT-{Guid.NewGuid():N}",
            CustomerId = customerId,
            SaleDate = DateTime.Now,
            TotalAmount = totalAmount,
            Discount = 0,
            NetAmount = totalAmount,
            PaidAmount = 0,
            Status = 1,
            Notes = "Concurrency integration test"
        };

        dbContext.Sales.Add(sale);

        await dbContext.SaveChangesAsync();

        var saleDetail = new SaleDetails
        {
            SaleId = sale.Id,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice,
            TotalPrice = totalAmount
        };

        dbContext.SaleDetails.Add(saleDetail);

        // Deduct sold quantity from product stock.
        product.StockQuantity -= quantity;

        await dbContext.SaveChangesAsync();

        return sale.Id;
    }
}
