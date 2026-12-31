
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IInventoryMovementRepository
        : IGenericRepository<InventoryMovement>
    {
        Task<IEnumerable<InventoryMovement>> GetAllWithTransactionsAsync();

        Task<InventoryMovement?> GetByIdWithTransactionsAsync(int id);
    }
}
