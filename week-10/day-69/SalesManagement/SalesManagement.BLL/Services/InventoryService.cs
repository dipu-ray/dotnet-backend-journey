
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

namespace SalesManagement.BLL.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public InventoryService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // Get All Inventory Transactions
        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetAllAsync()
        {
            var transactions =
                await _unitOfWork.Inventory.GetAllWithProductAsync();

            return transactions.Select(MapToDto).ToList();
        }

        // Get Inventory Transactions By Product
        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetByProductIdAsync(int productId)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            var transactions =
                await _unitOfWork.Inventory.GetByProductIdAsync(productId);

            return transactions.Select(MapToDto).ToList();
        }

        // Stock In
        public async Task StockInAsync(int productId, decimal quantity, string? remarks)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            await UpdateStockAsync(
                productId,
                quantity,
                InventoryTransactionType.StockIn,
                remarks);
        }

        // Stock Out
        public async Task StockOutAsync(int productId, decimal quantity, string? remarks)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            await UpdateStockAsync(
                productId,
                -quantity,
                InventoryTransactionType.StockOut,
                remarks);
        }

        // Stock Adjustment
        public async Task AdjustStockAsync(int productId, decimal newStock, string? remarks)
        {
            if (newStock < 0)
                throw new ArgumentException("Stock cannot be negative.");

            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            var previousStock = product.StockQuantity;
            var quantityChange = newStock - previousStock;

            await UpdateStockAsync(
                productId,
                quantityChange,
                InventoryTransactionType.Adjustment,
                remarks);
        }

        // Get Low Stock Products
        public async Task<IEnumerable<Product>> GetLowStockProductsAsync(decimal threshold)
        {
            if (threshold < 0)
                throw new ArgumentException("Threshold cannot be negative.");

            return await _context.Products
                .Where(p => p.IsActive && p.StockQuantity <= threshold)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();
        }

        // Get Inventory Stock Ledger
        public async Task<InventoryLedgerResponseDto> GetStockLedgerAsync(
            int productId,
            DateTime fromDate,
            DateTime toDate)
        {
            // Validate Date Range
            if (fromDate.Date > toDate.Date)
                throw new ArgumentException(
                    "From date cannot be greater than To date.");

            // Check Product
            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            var startDate = fromDate.Date;
            var endDateExclusive = toDate.Date.AddDays(1);

            // Get transactions before selected date range
            var previousTransactions = await _context.InventoryTransactions
                .Where(x =>
                    x.ProductId == productId &&
                    x.TransactionDate < startDate)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();

            // Get transactions within selected date range
            var transactions = await _context.InventoryTransactions
                .Where(x =>
                    x.ProductId == productId &&
                    x.TransactionDate >= startDate &&
                    x.TransactionDate < endDateExclusive)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();

            // Calculate Opening Stock
            decimal openingStock;

            if (previousTransactions.Any())
            {
                openingStock = previousTransactions.First().NewStock;
            }
            else if (transactions.Any())
            {
                openingStock = transactions
                    .OrderBy(x => x.TransactionDate)
                    .ThenBy(x => x.Id)
                    .First()
                    .PreviousStock;
            }
            else
            {
                // Fallback when no historical transaction exists
                openingStock = product.StockQuantity;
            }

            // Calculate Stock In
            // Includes normal Stock In and Sale Cancellation
            var totalStockIn = transactions
                .Where(x =>
                    x.TransactionType == InventoryTransactionType.StockIn ||
                    x.TransactionType == InventoryTransactionType.SaleCancellation)
                .Sum(x => x.QuantityChange);

            // Calculate Stock Out
            // Includes normal Stock Out and Sale
            var totalStockOut = transactions
                .Where(x =>
                    x.TransactionType == InventoryTransactionType.StockOut ||
                    x.TransactionType == InventoryTransactionType.Sale)
                .Sum(x => Math.Abs(x.QuantityChange));

            // Calculate Net Adjustment
            var totalAdjustment = transactions
                .Where(x =>
                    x.TransactionType == InventoryTransactionType.Adjustment)
                .Sum(x => x.QuantityChange);

            // Calculate Closing Stock
            var closingStock = transactions.Any()
                ? transactions.First().NewStock
                : openingStock;

            return new InventoryLedgerResponseDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductCode = product.ProductCode,

                FromDate = startDate,
                ToDate = toDate.Date,

                OpeningStock = openingStock,
                TotalStockIn = totalStockIn,
                TotalStockOut = totalStockOut,
                TotalAdjustment = totalAdjustment,
                ClosingStock = closingStock
            };
        }

        // Map Inventory Transaction Entity To DTO
        private static InventoryTransactionResponseDto MapToDto(
            InventoryTransaction transaction)
        {
            return new InventoryTransactionResponseDto
            {
                Id = transaction.Id,
                ProductId = transaction.ProductId,
                ProductName = transaction.Product?.Name ?? string.Empty,
                ProductCode = transaction.Product?.ProductCode ?? string.Empty,
                TransactionType = (int)transaction.TransactionType,
                QuantityChange = transaction.QuantityChange,
                PreviousStock = transaction.PreviousStock,
                NewStock = transaction.NewStock,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.TransactionDate
            };
        }

        // Update Product Stock And Save Transaction
        private async Task UpdateStockAsync(
            int productId,
            decimal quantityChange,
            InventoryTransactionType transactionType,
            string? remarks)
        {
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var product = await _unitOfWork.Products.GetByIdAsync(productId);

                if (product == null)
                    throw new KeyNotFoundException("Product not found.");

                var previousStock = product.StockQuantity;
                var newStock = previousStock + quantityChange;

                if (newStock < 0)
                    throw new InvalidOperationException("Insufficient stock.");

                product.StockQuantity = newStock;

                var inventoryTransaction = new InventoryTransaction
                {
                    ProductId = productId,
                    TransactionType = transactionType,
                    QuantityChange = quantityChange,
                    PreviousStock = previousStock,
                    NewStock = newStock,
                    Remarks = remarks,
                    TransactionDate = DateTime.UtcNow
                };

                await _unitOfWork.Inventory.AddAsync(inventoryTransaction);

                await _unitOfWork.SaveAsync();

                await dbTransaction.CommitAsync();
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }
    }
}
