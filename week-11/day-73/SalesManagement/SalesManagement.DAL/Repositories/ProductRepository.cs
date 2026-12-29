
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        // Get All Products with Category and Unit
        public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Unit)
                .ToListAsync();
        }

        // Get Product By ID with Category and Unit
        public async Task<Product?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Unit)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Check whether a ProductCode already exists
        public async Task<bool> ExistsByProductCodeAsync(
            string productCode,
            int? excludeProductId = null)
        {
            return await _dbSet.AnyAsync(p =>
                p.ProductCode == productCode &&
                (!excludeProductId.HasValue ||
                 p.Id != excludeProductId.Value));
        }

        // Check whether a category has products
        public async Task<bool> HasProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .AnyAsync(p => p.CategoryId == categoryId);
        }

        // Check whether a unit is used by products
        public async Task<bool> HasProductsByUnitAsync(int unitId)
        {
            return await _dbSet
                .AnyAsync(p => p.UnitId == unitId);
        }

        // Check whether a product has historical transactions
        public async Task<bool> HasProductTransactionsAsync(int productId)
        {
            bool hasPurchaseDetails = await _context.PurchaseDetails
                .AnyAsync(x => x.ProductId == productId);

            bool hasSaleDetails = await _context.SaleDetails
                .AnyAsync(x => x.ProductId == productId);

            bool hasPurchaseReturnDetails = await _context.PurchaseReturnDetails
                .AnyAsync(x => x.ProductId == productId);

            bool hasSaleReturnDetails = await _context.SaleReturnDetails
                .AnyAsync(x => x.ProductId == productId);

            bool hasInventoryTransactions = await _context.InventoryTransactions
                .AnyAsync(x => x.ProductId == productId);

            return hasPurchaseDetails
                || hasSaleDetails
                || hasPurchaseReturnDetails
                || hasSaleReturnDetails
                || hasInventoryTransactions;
        }
    }
}