
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface ICustomerCreditTransactionRepository
        : IGenericRepository<CustomerCreditTransaction>
    {
        Task<decimal> GetTotalCreditByCustomerIdAsync(int customerId);
    }
}
