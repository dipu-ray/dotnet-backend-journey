using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(ApplicationDbContext context)
            : base(context)
        {
        }
    }
}