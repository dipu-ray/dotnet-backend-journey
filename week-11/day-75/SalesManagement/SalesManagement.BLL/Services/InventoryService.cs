
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using System.Data;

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
        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetByProductIdAsync(
            int productId)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            var transactions =
                await _unitOfWork.Inventory.GetByProductIdAsync(productId);

            return transactions.Select(MapToDto).ToList();
        }

        // Stock In - Sellable Stock
        public async Task StockInAsync(
            int productId,
            decimal quantity,
            string? remarks)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            ValidateRemarks(remarks);

            await UpdateStockAsync(
                productId,
                quantity,
                null,
                InventoryTransactionType.StockIn,
                remarks);
        }

        // Stock Out - Sellable Stock
        public async Task StockOutAsync(
            int productId,
            decimal quantity,
            string? remarks)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            ValidateRemarks(remarks);

            await UpdateStockAsync(
                productId,
                -quantity,
                null,
                InventoryTransactionType.StockOut,
                remarks);
        }

        // Stock Adjustment - Sellable Stock
        public async Task AdjustStockAsync(
            int productId,
            decimal newStock,
            string? remarks)
        {
            if (newStock < 0)
                throw new ArgumentException(
                    "Stock cannot be negative.");

            ValidateRemarks(remarks);

            await UpdateStockAsync(
                productId,
                null,
                newStock,
                InventoryTransactionType.Adjustment,
                remarks);
        }

        // Get Low Stock Products - Sellable Stock Only
        public async Task<IEnumerable<Product>> GetLowStockProductsAsync(
            decimal threshold)
        {
            if (threshold < 0)
                throw new ArgumentException(
                    "Threshold cannot be negative.");

            return await _context.Products
                .AsNoTracking()
                .Where(p =>
                    p.IsActive &&
                    p.StockQuantity <= threshold)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();
        }

        // Get Inventory Stock Ledger
        public async Task<InventoryLedgerResponseDto> GetStockLedgerAsync(
            int productId,
            DateTime fromDate,
            DateTime toDate)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (fromDate.Date > toDate.Date)
                throw new ArgumentException(
                    "From date cannot be greater than To date.");

            if (toDate.Date == DateTime.MaxValue.Date)
                throw new ArgumentException(
                    "To date is outside the supported range.");

            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            var startDate = fromDate.Date;
            var endDateExclusive = toDate.Date.AddDays(1);

            // Calculate Ledger Separately By Stock Type
            async Task<(
                decimal Opening,
                decimal StockIn,
                decimal StockOut,
                decimal Adjustment,
                decimal Closing)> CalculateLedgerAsync(
                    InventoryStockType stockType)
            {
                var previousTransactions =
                    await _context.InventoryTransactions
                        .AsNoTracking()
                        .Where(x =>
                            x.ProductId == productId &&
                            x.StockType == stockType &&
                            x.TransactionDate < startDate)
                        .OrderByDescending(x => x.TransactionDate)
                        .ThenByDescending(x => x.Id)
                        .ToListAsync();

                var transactions =
                    await _context.InventoryTransactions
                        .AsNoTracking()
                        .Where(x =>
                            x.ProductId == productId &&
                            x.StockType == stockType &&
                            x.TransactionDate >= startDate &&
                            x.TransactionDate < endDateExclusive)
                        .OrderByDescending(x => x.TransactionDate)
                        .ThenByDescending(x => x.Id)
                        .ToListAsync();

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
                    openingStock = 0m;
                }

                var totalStockIn = transactions
                    .Where(x =>
                        x.TransactionType ==
                            InventoryTransactionType.StockIn ||
                        x.TransactionType ==
                            InventoryTransactionType.SaleCancellation)
                    .Sum(x => x.QuantityChange);

                var totalStockOut = transactions
                    .Where(x =>
                        x.TransactionType ==
                            InventoryTransactionType.StockOut ||
                        x.TransactionType ==
                            InventoryTransactionType.Sale)
                    .Sum(x => Math.Abs(x.QuantityChange));

                var totalAdjustment = transactions
                    .Where(x =>
                        x.TransactionType ==
                            InventoryTransactionType.Adjustment)
                    .Sum(x => x.QuantityChange);

                var closingStock = transactions.Any()
                    ? transactions.First().NewStock
                    : openingStock;

                return (
                    openingStock,
                    totalStockIn,
                    totalStockOut,
                    totalAdjustment,
                    closingStock);
            }

            var sellableLedger = await CalculateLedgerAsync(
                InventoryStockType.Sellable);

            var damagedLedger = await CalculateLedgerAsync(
                InventoryStockType.Damaged);

            return new InventoryLedgerResponseDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductCode = product.ProductCode,

                FromDate = startDate,
                ToDate = toDate.Date,

                // Sellable Stock
                OpeningStock = sellableLedger.Opening,
                TotalStockIn = sellableLedger.StockIn,
                TotalStockOut = sellableLedger.StockOut,
                TotalAdjustment = sellableLedger.Adjustment,
                ClosingStock = sellableLedger.Closing,

                // Damaged Stock
                OpeningDamagedStock = damagedLedger.Opening,
                TotalDamagedStockIn = damagedLedger.StockIn,
                TotalDamagedStockOut = damagedLedger.StockOut,
                TotalDamagedStockAdjustment = damagedLedger.Adjustment,
                ClosingDamagedStock = damagedLedger.Closing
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
                StockType = (int)transaction.StockType,
                QuantityChange = transaction.QuantityChange,
                PreviousStock = transaction.PreviousStock,
                NewStock = transaction.NewStock,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.TransactionDate
            };
        }

        // Validate Remarks
        private static void ValidateRemarks(string? remarks)
        {
            if (remarks?.Length > 500)
                throw new ArgumentException(
                    "Remarks cannot exceed 500 characters.");
        }

        // Update Product Stock And Save Transaction
        private async Task UpdateStockAsync(
            int productId,
            decimal? quantityChange,
            decimal? targetStock,
            InventoryTransactionType transactionType,
            string? remarks)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted);

            try
            {
                // Acquire SQL Server Product Row Lock
                var product = await _context.Products
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Products] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {productId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (product == null)
                    throw new KeyNotFoundException("Product not found.");

                // Read current stock after acquiring the lock
                var previousStock = product.StockQuantity;

                decimal newStock;
                decimal actualQuantityChange;

                if (transactionType ==
                    InventoryTransactionType.Adjustment)
                {
                    newStock = targetStock!.Value;
                    actualQuantityChange = newStock - previousStock;
                }
                else
                {
                    actualQuantityChange = quantityChange!.Value;
                    newStock = previousStock + actualQuantityChange;
                }

                if (newStock < 0)
                    throw new InvalidOperationException(
                        "Insufficient stock.");

                product.StockQuantity = newStock;

                var inventoryTransaction = new InventoryTransaction
                {
                    ProductId = productId,
                    TransactionType = transactionType,

                    // Manual inventory operations affect Sellable Stock
                    StockType = InventoryStockType.Sellable,

                    QuantityChange = actualQuantityChange,
                    PreviousStock = previousStock,
                    NewStock = newStock,
                    Remarks = remarks?.Trim(),
                    TransactionDate = DateTime.UtcNow
                };

                await _unitOfWork.Inventory.AddAsync(
                    inventoryTransaction);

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
