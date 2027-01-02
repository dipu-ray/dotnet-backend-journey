
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class InventoryRepository
        : GenericRepository<InventoryTransaction>, IInventoryRepository
    {
        public InventoryRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<InventoryTransaction>> GetByProductIdAsync(
            int productId)
        {
            return await _dbSet
                .Include(x => x.Product)
                .Include(x => x.InventoryMovement)
                .Where(x => x.ProductId == productId)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<InventoryTransaction>> GetAllWithProductAsync()
        {
            return await _dbSet
                .Include(x => x.Product)
                .Include(x => x.InventoryMovement)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}
