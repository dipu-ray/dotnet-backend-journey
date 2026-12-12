
namespace SalesManagement.DAL.Repositories
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISupplierRepository Suppliers { get; }
        ISaleRepository Sales { get; }
        ISaleDetailsRepository SaleDetails { get; }
        IPurchaseRepository Purchases { get; }

        ICustomerCreditTransactionRepository CustomerCreditTransactions { get; }

        Task SaveAsync();
    }
}
