
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithDetailsAsync();

        Task<Product?> GetByIdWithDetailsAsync(int id);
    }
}
