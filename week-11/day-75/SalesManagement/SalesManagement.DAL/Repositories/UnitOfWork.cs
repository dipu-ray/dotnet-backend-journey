
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        // Specific Repositories
        public IProductRepository Products { get; }
        public ICustomerRepository Customers { get; }
        public ISaleRepository Sales { get; }
        public ISaleDetailsRepository SaleDetails { get; }
        public IInventoryRepository Inventory { get; }
        public IInventoryMovementRepository InventoryMovements { get; }
        public IPurchaseRepository Purchases { get; }

        // Generic Repositories
        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Unit> Units { get; }
        public IGenericRepository<Supplier> Suppliers { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IProductRepository products,
            ICustomerRepository customers,
            ISaleRepository sales,
            ISaleDetailsRepository saleDetails,
            IInventoryRepository inventory,
            IInventoryMovementRepository inventoryMovements,
            IPurchaseRepository purchases,
            IGenericRepository<Category> categories,
            IGenericRepository<Unit> units,
            IGenericRepository<Supplier> suppliers)
        {
            _context = context;

            Products = products;
            Customers = customers;
            Sales = sales;
            SaleDetails = saleDetails;
            Inventory = inventory;
            InventoryMovements = inventoryMovements;
            Purchases = purchases;

            Categories = categories;
            Units = units;
            Suppliers = suppliers;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
