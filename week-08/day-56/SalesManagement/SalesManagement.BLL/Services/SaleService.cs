using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class SaleService : ISaleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public SaleService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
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

        public async Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Save main Sale
                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveAsync();

                // Save Sale Details and update stock
                foreach (var detail in saleDetails)
                {
                    detail.SaleId = sale.Id;

                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.Id == detail.ProductId);

                    if (product == null)
                    {
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                    }

                    if (detail.Quantity <= 0)
                    {
                        throw new Exception(
                            "Product quantity must be greater than zero.");
                    }

                    if (product.StockQuantity < detail.Quantity)
                    {
                        throw new Exception(
                            $"Insufficient stock for {product.Name}.");
                    }

                    product.StockQuantity -= detail.Quantity;

                    await _unitOfWork.SaleDetails.AddAsync(detail);
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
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