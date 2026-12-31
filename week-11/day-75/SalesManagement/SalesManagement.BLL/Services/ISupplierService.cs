
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierResponseDto>> GetAllAsync();

        Task<SupplierResponseDto?> GetByIdAsync(int id);

        Task<SupplierResponseDto> CreateAsync(
            CreateSupplierRequestDto request);

        Task<bool> UpdateAsync(
            int id,
            UpdateSupplierRequestDto request);

        Task<bool> DeleteAsync(int id);

        Task<SupplierLedgerResponseDto?> GetLedgerAsync(
            int supplierId,
            DateOnly? fromDate = null,
            DateOnly? toDate = null);

        Task<bool> CreateLedgerAdjustmentAsync(
            CreateSupplierLedgerAdjustmentDto request);
    }
}
