
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class InventoryMovementRepository
        : GenericRepository<InventoryMovement>,
          IInventoryMovementRepository
    {
        public InventoryMovementRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<InventoryMovement>>
            GetAllWithTransactionsAsync()
        {
            return await _dbSet
                .Include(x => x.Transactions)
                    .ThenInclude(x => x.Product)
                .OrderByDescending(x => x.MovementDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<InventoryMovement?>
            GetByIdWithTransactionsAsync(int id)
        {
            return await _dbSet
                .Include(x => x.Transactions)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
