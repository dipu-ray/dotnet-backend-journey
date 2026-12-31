using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IPurchaseRepository : IGenericRepository<Purchase>
    {
        Task<IEnumerable<Purchase>> GetAllWithDetailsAsync();

        Task<Purchase?> GetByIdWithDetailsAsync(int id);
    }
}