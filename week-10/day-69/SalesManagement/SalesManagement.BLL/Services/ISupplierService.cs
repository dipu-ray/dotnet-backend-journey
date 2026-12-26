
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface ISupplierService
    {
        // Get All Suppliers
        Task<IEnumerable<SupplierResponseDto>> GetAllAsync();

        // Get Supplier By ID
        Task<SupplierResponseDto?> GetByIdAsync(int id);

        // Create Supplier
        Task<SupplierResponseDto> CreateAsync(CreateSupplierRequestDto request);

        // Update Supplier
        Task<bool> UpdateAsync(int id, UpdateSupplierRequestDto request);

        // Delete Supplier
        Task<bool> DeleteAsync(int id);

        // Get Supplier Ledger
        Task<SupplierLedgerResponseDto?> GetLedgerAsync(
            int supplierId,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        // Create Manual Debit / Credit Adjustment
        Task<bool> CreateLedgerAdjustmentAsync(
            CreateSupplierLedgerAdjustmentDto request);
    }
}
