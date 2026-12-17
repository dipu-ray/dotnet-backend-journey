
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface IPurchaseService
    {
        Task<IEnumerable<Purchase>> GetAllAsync();

        Task<Purchase?> GetByIdAsync(int id);

        Task<IEnumerable<PurchaseResponseDto>> GetAllWithDetailsAsync();

        Task<PurchaseResponseDto?> GetDetailsByIdAsync(int id);

        // GET PURCHASE INVOICE BY ID
        Task<PurchaseInvoiceResponseDto?> GetInvoiceByIdAsync(int id);

        Task AddAsync(Purchase purchase);

        // CREATE PURCHASE WITH DETAILS AND PAYMENTS
        Task AddWithDetailsAsync(
            Purchase purchase,
            List<PurchaseDetails> purchaseDetails,
            List<PurchasePayment> payments);

        Task UpdateAsync(Purchase purchase);

        // ADD PAYMENT TO EXISTING PURCHASE
        Task AddPaymentAsync(int purchaseId, PurchasePayment payment);

        // CANCEL PURCHASE
        Task CancelPurchaseAsync(int id, string cancellationReason);
    }
}
