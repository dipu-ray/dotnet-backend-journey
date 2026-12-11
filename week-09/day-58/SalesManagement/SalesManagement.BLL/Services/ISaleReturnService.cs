
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface ISaleReturnService
    {
        // CREATE SALE RETURN
        Task<SaleReturnResponseDto> CreateReturnAsync(
            SaleReturnRequestDto request);

        // GET ALL RETURNS OF A SALE
        Task<IEnumerable<SaleReturnResponseDto>> GetReturnsBySaleIdAsync(
            int saleId);

        // GET RETURN DETAILS BY ID
        Task<SaleReturnResponseDto?> GetReturnByIdAsync(
            int id);
    }
}
