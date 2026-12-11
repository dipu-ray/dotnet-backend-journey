
namespace SalesManagement.DAL.Repositories
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISaleRepository Sales { get; }
        ISaleDetailsRepository SaleDetails { get; }

        ICustomerCreditTransactionRepository CustomerCreditTransactions { get; }

        Task SaveAsync();
    }
}
