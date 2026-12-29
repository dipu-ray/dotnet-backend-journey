
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseResponseDto>> GetAllAsync();

        Task<PurchaseResponseDto?> GetByIdAsync(int id);

        Task<PurchaseResponseDto> CreateAsync(
            CreatePurchaseRequestDto request);

        Task<bool> AddPaymentAsync(
            int purchaseId,
            CreatePurchasePaymentRequestDto request);

        Task<bool> CancelAsync(
            int purchaseId,
            CancelPurchaseRequestDto request);

        // Purchase Return
        Task<IEnumerable<PurchaseReturnResponseDto>>
            GetReturnsByPurchaseIdAsync(int purchaseId);

        Task<PurchaseReturnResponseDto> CreateReturnAsync(
            CreatePurchaseReturnRequestDto request);

        // Purchase Payment History
        Task<IEnumerable<PurchasePaymentResponseDto>>
            GetPaymentsByPurchaseIdAsync(int purchaseId);
    }
}
