using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public interface IUnitService
    {
        Task<IEnumerable<Unit>> GetAllAsync();

        Task<Unit?> GetByIdAsync(int id);

        Task<Unit> CreateAsync(Unit unit);

        Task<bool> UpdateAsync(int id, Unit unit);

        Task<bool> DeleteAsync(int id);
    }
}