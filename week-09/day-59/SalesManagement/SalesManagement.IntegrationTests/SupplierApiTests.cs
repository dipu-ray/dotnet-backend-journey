
using System.Net;
using System.Net.Http.Json;
using SalesManagement.Model.Entities;
using Xunit;

namespace SalesManagement.IntegrationTests
{
    public class SupplierApiTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public SupplierApiTests(
            CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Supplier_CRUD_Should_Work_Successfully()
        {
            // 1. CREATE SUPPLIER
            var supplier = new Supplier
            {
                Name = "Integration Test Supplier",
                Phone = "01711000000",
                Email = "integration@test.com",
                Address = "Dhaka, Bangladesh",
                OpeningBalance = 15000
            };

            var createResponse = await _client.PostAsJsonAsync(
                "/api/Suppliers", supplier);

            Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);

            var createdSupplier =
                await createResponse.Content.ReadFromJsonAsync<Supplier>();

            Assert.NotNull(createdSupplier);
            Assert.True(createdSupplier.Id > 0);

            int supplierId = createdSupplier.Id;


            // 2. GET ALL SUPPLIERS
            var getAllResponse = await _client.GetAsync("/api/Suppliers");

            Assert.Equal(HttpStatusCode.OK, getAllResponse.StatusCode);

            var suppliers =
                await getAllResponse.Content.ReadFromJsonAsync<List<Supplier>>();

            Assert.NotNull(suppliers);
            Assert.Contains(suppliers, s => s.Id == supplierId);


            // 3. GET SUPPLIER BY ID
            var getByIdResponse = await _client.GetAsync(
                $"/api/Suppliers/{supplierId}");

            Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);


            // 4. UPDATE SUPPLIER
            createdSupplier.Name = "Updated Integration Supplier";
            createdSupplier.Phone = "01811000000";
            createdSupplier.OpeningBalance = 20000;

            var updateResponse = await _client.PutAsJsonAsync(
                $"/api/Suppliers/{supplierId}", createdSupplier);

            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);


            // 5. VERIFY UPDATE
            var updatedSupplier = await _client.GetFromJsonAsync<Supplier>(
                $"/api/Suppliers/{supplierId}");

            Assert.NotNull(updatedSupplier);
            Assert.Equal("Updated Integration Supplier", updatedSupplier.Name);
            Assert.Equal(20000, updatedSupplier.OpeningBalance);


            // 6. DELETE SUPPLIER
            var deleteResponse = await _client.DeleteAsync(
                $"/api/Suppliers/{supplierId}");

            Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);


            // 7. VERIFY DELETE
            var deletedResponse = await _client.GetAsync(
                $"/api/Suppliers/{supplierId}");

            Assert.Equal(HttpStatusCode.NotFound, deletedResponse.StatusCode);
        }
    }
}
