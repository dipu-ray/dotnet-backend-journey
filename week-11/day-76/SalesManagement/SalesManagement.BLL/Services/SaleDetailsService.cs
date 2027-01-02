using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class SaleDetailsService : ISaleDetailsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaleDetailsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SaleDetails>> GetAllAsync()
        {
            return await _unitOfWork.SaleDetails.GetAllAsync();
        }

        public async Task<SaleDetails?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _unitOfWork.SaleDetails.GetByIdAsync(id);
        }
    }
}