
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
    }
}
