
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
        IInventoryMovementRepository InventoryMovements { get; }
        IPurchaseRepository Purchases { get; }

        // Generic Repositories
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Unit> Units { get; }
        IGenericRepository<Supplier> Suppliers { get; }

        // Save Changes
        Task SaveAsync();
    }
}
