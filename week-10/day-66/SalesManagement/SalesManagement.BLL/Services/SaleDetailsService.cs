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
            return await _unitOfWork.SaleDetails.GetByIdAsync(id);
        }

        public async Task AddAsync(SaleDetails saleDetails)
        {
            await _unitOfWork.SaleDetails.AddAsync(saleDetails);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SaleDetails saleDetails)
        {
            var existingSaleDetails = await _unitOfWork.SaleDetails.GetByIdAsync(saleDetails.Id);

            if (existingSaleDetails != null)
            {
                existingSaleDetails.SaleId = saleDetails.SaleId;
                existingSaleDetails.ProductId = saleDetails.ProductId;
                existingSaleDetails.Quantity = saleDetails.Quantity;
                existingSaleDetails.UnitPrice = saleDetails.UnitPrice;
                existingSaleDetails.TotalPrice = saleDetails.TotalPrice;

                await _unitOfWork.SaveAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var saleDetails = await _unitOfWork.SaleDetails.GetByIdAsync(id);

            if (saleDetails != null)
            {
                _unitOfWork.SaleDetails.Delete(saleDetails);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}