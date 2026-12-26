
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class PurchaseRepository : GenericRepository<Purchase>, IPurchaseRepository
    {
        public PurchaseRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Purchase>> GetAllWithDetailsAsync()
        {
            return await _context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseDetails)
                    .ThenInclude(pd => pd.Product)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();
        }

        public async Task<Purchase?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseDetails)
                    .ThenInclude(pd => pd.Product)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
