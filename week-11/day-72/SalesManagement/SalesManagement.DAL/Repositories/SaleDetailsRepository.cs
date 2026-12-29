using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class SaleDetailsRepository : GenericRepository<SaleDetails>, ISaleDetailsRepository
    {
        public SaleDetailsRepository(ApplicationDbContext context)
            : base(context)
        {
        }
    }
}