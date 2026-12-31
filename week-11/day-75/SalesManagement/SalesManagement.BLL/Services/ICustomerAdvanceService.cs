
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface ICustomerAdvanceService
    {
        // Get customer's current usable advance wallet balance
        Task<decimal> GetAvailableBalanceAsync(int customerId);

        // Get customer's advance wallet transaction history
        Task<CustomerAdvanceWalletResponseDto?> GetWalletAsync(
            int customerId);
    }
}
