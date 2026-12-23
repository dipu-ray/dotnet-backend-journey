using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        // Get All Products with Category and Unit
        Task<IEnumerable<Product>> GetAllWithDetailsAsync();

        // Get Product By ID with Category and Unit
        Task<Product?> GetByIdWithDetailsAsync(int id);

        // Check whether a ProductCode already exists
        Task<bool> ExistsByProductCodeAsync(
            string productCode,
            int? excludeProductId = null);

        // Check whether a category has products
        Task<bool> HasProductsByCategoryAsync(int categoryId);

        // Check whether a unit is used by products
        Task<bool> HasProductsByUnitAsync(int unitId);

        // Check whether a product has historical transactions
        Task<bool> HasProductTransactionsAsync(int productId);
    }
}