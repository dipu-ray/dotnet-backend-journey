
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int id);

        Task AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);

        Task DeleteAsync(int id);

        // Customer Ledger
        Task<CustomerLedgerResponseDto?> GetLedgerAsync(
            int customerId,
            DateTime? fromDate = null,
            DateTime? toDate = null);
    }
}
