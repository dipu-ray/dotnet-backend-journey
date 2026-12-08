using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class SaleService : ISaleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Sale>> GetAllAsync()
        {
            return await _unitOfWork.Sales.GetAllAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Sales.GetByIdAsync(id);
        }

        public async Task AddAsync(Sale sale)
        {
            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Sale sale)
        {
            var existingSale = await _unitOfWork.Sales.GetByIdAsync(sale.Id);

            if (existingSale != null)
            {
                existingSale.InvoiceNumber = sale.InvoiceNumber;
                existingSale.CustomerId = sale.CustomerId;
                existingSale.SaleDate = sale.SaleDate;
                existingSale.TotalAmount = sale.TotalAmount;
                existingSale.Discount = sale.Discount;
                existingSale.NetAmount = sale.NetAmount;
                existingSale.Notes = sale.Notes;

                await _unitOfWork.SaveAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var sale = await _unitOfWork.Sales.GetByIdAsync(id);

            if (sale != null)
            {
                _unitOfWork.Sales.Delete(sale);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}