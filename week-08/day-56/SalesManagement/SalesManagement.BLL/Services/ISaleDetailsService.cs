using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public interface ISaleDetailsService
    {
        Task<IEnumerable<SaleDetails>> GetAllAsync();
        Task<SaleDetails?> GetByIdAsync(int id);
        Task AddAsync(SaleDetails saleDetails);
        Task UpdateAsync(SaleDetails saleDetails);
        Task DeleteAsync(int id);
    }
}