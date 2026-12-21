using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryTransactionResponseDto>> GetAllAsync();

        Task<IEnumerable<InventoryTransactionResponseDto>> GetByProductIdAsync(int productId);

        Task StockInAsync(int productId, decimal quantity, string? remarks);

        Task StockOutAsync(int productId, decimal quantity, string? remarks);

        Task AdjustStockAsync(int productId, decimal newStock, string? remarks);

        Task<IEnumerable<Product>> GetLowStockProductsAsync(decimal threshold);

        // Get Inventory Stock Ledger
        Task<InventoryLedgerResponseDto> GetStockLedgerAsync(
            int productId,
            DateTime fromDate,
            DateTime toDate);
    }
}