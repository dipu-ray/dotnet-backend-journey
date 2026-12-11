
using SalesManagement.DAL.Data;

namespace SalesManagement.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IProductRepository Products { get; }
        public ICustomerRepository Customers { get; }
        public ISaleRepository Sales { get; }
        public ISaleDetailsRepository SaleDetails { get; }

        public ICustomerCreditTransactionRepository CustomerCreditTransactions { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IProductRepository products,
            ICustomerRepository customers,
            ISaleRepository sales,
            ISaleDetailsRepository saleDetails,
            ICustomerCreditTransactionRepository customerCreditTransactions)
        {
            _context = context;
            Products = products;
            Customers = customers;
            Sales = sales;
            SaleDetails = saleDetails;
            CustomerCreditTransactions = customerCreditTransactions;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
