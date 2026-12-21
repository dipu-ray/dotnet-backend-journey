using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IUnitOfWork
    {
        // Specific Repositories
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISaleRepository Sales { get; }
        ISaleDetailsRepository SaleDetails { get; }
        IInventoryRepository Inventory { get; }

        // Generic Repositories
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Unit> Units { get; }

        // Save Changes
        Task SaveAsync();
    }
}