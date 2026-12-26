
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

        Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails);

        Task UpdateAsync(Sale sale);

        Task DeleteAsync(int id);

        // Add Payment to Existing Sale
        Task<bool> AddPaymentAsync(
            int saleId,
            CreateSalePaymentRequestDto request);

        // Create Sale Return
        Task<SaleReturnResponseDto> CreateReturnAsync(
            CreateSaleReturnRequestDto request);

        // Get All Returns of a Sale
        Task<IEnumerable<SaleReturnResponseDto>> GetReturnsBySaleIdAsync(
            int saleId);

        // Get Return Details by Return ID
        Task<SaleReturnResponseDto?> GetReturnByIdAsync(
            int returnId);
    }
}
