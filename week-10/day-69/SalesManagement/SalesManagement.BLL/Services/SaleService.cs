
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.BLL.Exceptions;

namespace SalesManagement.BLL.Services
{
    public class SaleService : ISaleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public SaleService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // GET ALL SALES
        public async Task<IEnumerable<Sale>> GetAllAsync()
        {
            return await _unitOfWork.Sales.GetAllAsync();
        }

        // GET SALE BY ID
        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Sales.GetByIdAsync(id);
        }

        // GET ALL SALES WITH CUSTOMER AND PRODUCT DETAILS
        public async Task<IEnumerable<SaleResponseDto>> GetAllWithDetailsAsync()
        {
            var sales = await (
                from sale in _context.Sales.AsNoTracking()
                join customer in _context.Customers.AsNoTracking()
                    on sale.CustomerId equals customer.Id
                select new SaleResponseDto
                {
                    Id = sale.Id,
                    InvoiceNumber = sale.InvoiceNumber,
                    CustomerId = sale.CustomerId,
                    CustomerName = customer.Name,
                    SaleDate = sale.SaleDate,
                    TotalAmount = sale.TotalAmount,
                    Discount = sale.Discount,
                    NetAmount = sale.NetAmount,
                    PaidAmount = sale.PaidAmount,
                    Status = sale.Status,
                    CancellationReason = sale.CancellationReason,
                    CancelledAt = sale.CancelledAt,
                    Notes = sale.Notes
                }
            ).ToListAsync();

            var saleIds = sales.Select(s => s.Id).ToList();

            var items = await (
                from detail in _context.SaleDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where saleIds.Contains(detail.SaleId)
                select new
                {
                    detail.SaleId,
                    Item = new SaleDetailResponseDto
                    {
                        Id = detail.Id,
                        ProductId = detail.ProductId,
                        ProductName = product.Name,
                        ProductCode = product.ProductCode,
                        Quantity = detail.Quantity,
                        UnitPrice = detail.UnitPrice,
                        TotalPrice = detail.TotalPrice
                    }
                }
            ).ToListAsync();

            foreach (var sale in sales)
            {
                sale.Items = items
                    .Where(x => x.SaleId == sale.Id)
                    .Select(x => x.Item)
                    .ToList();
            }

            return sales;
        }

        // GET SINGLE SALE WITH FULL DETAILS
        public async Task<SaleResponseDto?> GetDetailsByIdAsync(int id)
        {
            var sale = await (
                from s in _context.Sales.AsNoTracking()
                join customer in _context.Customers.AsNoTracking()
                    on s.CustomerId equals customer.Id
                where s.Id == id
                select new SaleResponseDto
                {
                    Id = s.Id,
                    InvoiceNumber = s.InvoiceNumber,
                    CustomerId = s.CustomerId,
                    CustomerName = customer.Name,
                    SaleDate = s.SaleDate,
                    TotalAmount = s.TotalAmount,
                    Discount = s.Discount,
                    NetAmount = s.NetAmount,
                    PaidAmount = s.PaidAmount,
                    Status = s.Status,
                    CancellationReason = s.CancellationReason,
                    CancelledAt = s.CancelledAt,
                    Notes = s.Notes
                }
            ).FirstOrDefaultAsync();

            if (sale == null)
                return null;

            sale.Items = await (
                from detail in _context.SaleDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.SaleId == id
                select new SaleDetailResponseDto
                {
                    Id = detail.Id,
                    ProductId = detail.ProductId,
                    ProductName = product.Name,
                    ProductCode = product.ProductCode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice
                }
            ).ToListAsync();

            return sale;
        }

        // ADD SALE WITH DETAILS, STOCK UPDATE AND INVENTORY LEDGER
        public async Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails)
        {
            if (sale == null)
                throw new InvalidOperationException(
                    "Sale information is required.");

            if (saleDetails == null || saleDetails.Count == 0)
                throw new InvalidOperationException(
                    "At least one product is required.");

            if (string.IsNullOrWhiteSpace(sale.InvoiceNumber))
                throw new InvalidOperationException(
                    "Invoice number is required.");

            sale.InvoiceNumber = sale.InvoiceNumber.Trim();

            var invoiceExists = await _context.Sales
                .AnyAsync(s => s.InvoiceNumber == sale.InvoiceNumber);

            if (invoiceExists)
                throw new DuplicateInvoiceException(
                    sale.InvoiceNumber);

            if (sale.CustomerId <= 0)
                throw new InvalidOperationException(
                    "Please select a valid customer.");

            var customerExists = await _context.Customers
                .AnyAsync(c => c.Id == sale.CustomerId);

            if (!customerExists)
                throw new InvalidOperationException(
                    $"Customer ID {sale.CustomerId} not found.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                if (productIds.Any(id => id <= 0))
                    throw new InvalidOperationException(
                        "Invalid product ID.");

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var detail in saleDetails)
                {
                    if (detail.Quantity <= 0)
                        throw new InvalidOperationException(
                            "Product quantity must be greater than zero.");

                    if (!products.ContainsKey(detail.ProductId))
                        throw new InvalidOperationException(
                            $"Product ID {detail.ProductId} not found.");

                    var product = products[detail.ProductId];

                    if (!product.IsActive)
                        throw new InvalidOperationException(
                            $"Product '{product.Name}' is inactive and cannot be sold.");
                }

                var groupedItems = saleDetails
                    .GroupBy(x => x.ProductId)
                    .ToList();

                foreach (var group in groupedItems)
                {
                    var product = products[group.Key];
                    var totalQuantity = group.Sum(x => x.Quantity);

                    if (product.StockQuantity < totalQuantity)
                        throw new InvalidOperationException(
                            $"Insufficient stock for {product.Name}. " +
                            $"Available: {product.StockQuantity}, " +
                            $"Requested: {totalQuantity}.");
                }

                // Always use selling price from database
                foreach (var detail in saleDetails)
                {
                    var product = products[detail.ProductId];

                    detail.UnitPrice = product.SellingPrice;
                    detail.TotalPrice =
                        detail.Quantity * detail.UnitPrice;
                }

                sale.TotalAmount =
                    saleDetails.Sum(x => x.TotalPrice);

                if (sale.Discount < 0 ||
                    sale.Discount > sale.TotalAmount)
                {
                    throw new InvalidOperationException(
                        "Invalid discount amount.");
                }

                sale.NetAmount =
                    sale.TotalAmount - sale.Discount;

                // Payment and status are controlled by backend
                sale.PaidAmount = 0;
                sale.Status = 1;
                sale.CancellationReason = null;
                sale.CancelledAt = null;

                sale.Notes = sale.Notes?.Trim();

                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveAsync();

                foreach (var detail in saleDetails)
                {
                    detail.SaleId = sale.Id;

                    await _unitOfWork.SaleDetails.AddAsync(detail);
                }

                // Update Stock and Create Inventory Ledger Transactions
                foreach (var group in groupedItems)
                {
                    var product = products[group.Key];

                    var previousStock = product.StockQuantity;
                    var quantity = group.Sum(x => x.Quantity);
                    var newStock = previousStock - quantity;

                    product.StockQuantity = newStock;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType = InventoryTransactionType.Sale,
                        QuantityChange = -quantity,
                        PreviousStock = previousStock,
                        NewStock = newStock,
                        Remarks = $"Stock reduced for Sale Invoice: {sale.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _unitOfWork.Inventory.AddAsync(
                        inventoryTransaction);
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ADD PAYMENT TO EXISTING SALE
        // Uses SQL Server locking to prevent concurrent overpayment.
        public async Task<bool> AddPaymentAsync(
            int saleId,
            CreateSalePaymentRequestDto request)
        {
            if (saleId <= 0)
                throw new InvalidOperationException(
                    "Invalid sale ID.");

            if (request == null)
                throw new InvalidOperationException(
                    "Payment request is required.");

            if (request.Amount <= 0)
                throw new InvalidOperationException(
                    "Payment amount must be greater than zero.");

            if (request.PaymentMethod < 1 ||
                request.PaymentMethod > 4)
            {
                throw new InvalidOperationException(
                    "Invalid payment method.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // Acquire update lock on the Sale row.
                // The lock remains until transaction completes.
                var sale = await _context.Sales
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Sales] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {saleId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (sale == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Refresh tracked entity with the latest database values.
                // The SQL update lock is already held by this transaction.
                await _context.Entry(sale).ReloadAsync();

                if (sale.Status != 1)
                    throw new InvalidOperationException(
                        "Payment cannot be added to an inactive sale.");

                var dueAmount =
                    sale.NetAmount - sale.PaidAmount;

                if (dueAmount <= 0)
                    throw new InvalidOperationException(
                        "This sale has no outstanding due.");

                if (request.Amount > dueAmount)
                    throw new InvalidOperationException(
                        $"Payment amount cannot exceed due amount. " +
                        $"Due: {dueAmount:0.00}");

                var payment = new SalePayment
                {
                    SaleId = saleId,
                    Amount = request.Amount,
                    PaymentMethod = request.PaymentMethod,
                    PaymentDate = DateTime.UtcNow,
                    Notes = request.Notes?.Trim()
                };

                await _context.SalePayments.AddAsync(payment);

                sale.PaidAmount += request.Amount;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // UPDATE SALE
        // Only Notes can be updated for active sales.
        public async Task UpdateAsync(Sale sale)
        {
            if (sale == null)
                throw new InvalidOperationException(
                    "Sale information is required.");

            if (sale.Id <= 0)
                throw new InvalidOperationException(
                    "Invalid sale ID.");

            var existingSale =
                await _unitOfWork.Sales.GetByIdAsync(sale.Id);

            if (existingSale == null)
                throw new InvalidOperationException(
                    "Sale not found.");

            // Only active sales can be updated
            if (existingSale.Status != 1)
                throw new InvalidOperationException(
                    "Only active sales can be updated.");

            bool financialDataChanged =
                !string.Equals(
                    sale.InvoiceNumber?.Trim(),
                    existingSale.InvoiceNumber,
                    StringComparison.Ordinal)
                ||
                sale.CustomerId != existingSale.CustomerId
                ||
                sale.SaleDate != existingSale.SaleDate
                ||
                sale.TotalAmount != existingSale.TotalAmount
                ||
                sale.Discount != existingSale.Discount
                ||
                sale.NetAmount != existingSale.NetAmount;

            if (financialDataChanged)
                throw new InvalidOperationException(
                    "Sale invoice, customer, date and financial details " +
                    "cannot be changed after creation.");

            existingSale.Notes = sale.Notes?.Trim();

            await _unitOfWork.SaveAsync();
        }

        // DELETE SALE, RESTORE STOCK AND CREATE INVENTORY LEDGER
        // Uses SQL Server locking to prevent concurrent payment/deletion.
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new InvalidOperationException(
                    "Invalid sale ID.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // Acquire update lock on the Sale row.
                // AddPaymentAsync uses the same locking strategy.
                var sale = await _context.Sales
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Sales] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {id}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (sale == null)
                {
                    await transaction.RollbackAsync();
                    return;
                }

                // Refresh tracked entity with the latest database values.
                // The SQL update lock is already held by this transaction.
                await _context.Entry(sale).ReloadAsync();

                // Only active sales can be deleted.
                if (sale.Status != 1)
                    throw new InvalidOperationException(
                        "Cancelled or returned sales cannot be deleted.");

                // Check payment history while holding the Sale row lock.
                var hasPayments = await _context.SalePayments
                    .AnyAsync(p => p.SaleId == id);

                if (hasPayments || sale.PaidAmount > 0)
                    throw new InvalidOperationException(
                        "This sale cannot be deleted because payment history exists.");

                // Check return history inside the transaction.
                var hasReturns = await _context.SaleReturns
                    .AnyAsync(r => r.SaleId == id);

                if (hasReturns)
                    throw new InvalidOperationException(
                        "This sale cannot be deleted because return history exists.");

                var saleDetails = await _context.SaleDetails
                    .Where(sd => sd.SaleId == id)
                    .ToListAsync();

                var productIds = saleDetails
                    .Select(sd => sd.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                // Group sale details by product.
                var groupedItems = saleDetails
                    .GroupBy(sd => sd.ProductId)
                    .ToList();

                // Restore stock and create cancellation ledger transactions.
                foreach (var group in groupedItems)
                {
                    var productId = group.Key;

                    if (!products.TryGetValue(
                        productId, out var product))
                    {
                        throw new InvalidOperationException(
                            $"Product ID {productId} not found. " +
                            "Sale cannot be deleted.");
                    }

                    var previousStock = product.StockQuantity;
                    var quantity = group.Sum(x => x.Quantity);
                    var newStock = previousStock + quantity;

                    product.StockQuantity = newStock;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType =
                            InventoryTransactionType.SaleCancellation,
                        QuantityChange = quantity,
                        PreviousStock = previousStock,
                        NewStock = newStock,
                        Remarks =
                            $"Stock restored for deleted Sale Invoice: {sale.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _unitOfWork.Inventory.AddAsync(
                        inventoryTransaction);
                }

                _context.SaleDetails.RemoveRange(saleDetails);

                _context.Sales.Remove(sale);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
