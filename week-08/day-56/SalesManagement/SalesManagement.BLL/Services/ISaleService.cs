using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetAllAsync();
        Task<Sale?> GetByIdAsync(int id);
        Task AddAsync(Sale sale);
        Task AddWithDetailsAsync(Sale sale, List<SaleDetails> saleDetails);
        Task UpdateAsync(Sale sale);
        Task DeleteAsync(int id);
    }
}