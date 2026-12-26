using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IInventoryRepository : IGenericRepository<InventoryTransaction>
    {
        Task<IEnumerable<InventoryTransaction>> GetByProductIdAsync(int productId);

        Task<IEnumerable<InventoryTransaction>> GetAllWithProductAsync();
    }
}