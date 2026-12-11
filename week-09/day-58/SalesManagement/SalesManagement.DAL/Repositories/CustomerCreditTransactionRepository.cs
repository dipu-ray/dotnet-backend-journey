
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;
using SalesManagement.Model.Enums;

namespace SalesManagement.DAL.Repositories
{
    public class CustomerCreditTransactionRepository
        : GenericRepository<CustomerCreditTransaction>,
          ICustomerCreditTransactionRepository
    {
        public CustomerCreditTransactionRepository(
            ApplicationDbContext context)
            : base(context)
        {
        }

        // GET CUSTOMER NET CREDIT BALANCE
        public async Task<decimal> GetTotalCreditByCustomerIdAsync(
            int customerId)
        {
            return await _dbSet
                .Where(x => x.CustomerId == customerId)
                .SumAsync(x =>
                    x.TransactionType == CustomerCreditTransactionType.Credit
                        ? x.Amount
                        : -x.Amount);
        }
    }
}
