
using SalesManagement.DAL.Data;

namespace SalesManagement.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IProductRepository Products { get; }
        public ICustomerRepository Customers { get; }
        public ISupplierRepository Suppliers { get; }
        public ISaleRepository Sales { get; }
        public ISaleDetailsRepository SaleDetails { get; }
        public IPurchaseRepository Purchases { get; }

        public ICustomerCreditTransactionRepository CustomerCreditTransactions { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IProductRepository products,
            ICustomerRepository customers,
            ISupplierRepository suppliers,
            ISaleRepository sales,
            ISaleDetailsRepository saleDetails,
            IPurchaseRepository purchases,
            ICustomerCreditTransactionRepository customerCreditTransactions)
        {
            _context = context;
            Products = products;
            Customers = customers;
            Suppliers = suppliers;
            Sales = sales;
            SaleDetails = saleDetails;
            Purchases = purchases;
            CustomerCreditTransactions = customerCreditTransactions;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
