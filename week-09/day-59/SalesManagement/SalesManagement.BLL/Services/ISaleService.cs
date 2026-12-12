
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetAllAsync();

        Task<Sale?> GetByIdAsync(int id);

        Task<IEnumerable<SaleResponseDto>> GetAllWithDetailsAsync();

        Task<SaleResponseDto?> GetDetailsByIdAsync(int id);

        // GET INVOICE BY SALE ID
        Task<InvoiceResponseDto?> GetInvoiceByIdAsync(int id);

        Task AddAsync(Sale sale);

        // CREATE SALE WITH DETAILS AND PAYMENTS
        Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails,
            List<SalePayment> payments);

        Task UpdateAsync(Sale sale);

        // ADD PAYMENT TO EXISTING SALE
        Task AddPaymentAsync(int saleId, SalePayment payment);

        // CANCEL SALE
        Task CancelSaleAsync(int id, string cancellationReason);
    }
}
