
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;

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

        // ADD SALE
        public async Task AddAsync(Sale sale)
        {
            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.SaveAsync();
        }

        // ADD SALE WITH DETAILS AND STOCK UPDATE
        public async Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails)
        {
            if (saleDetails == null || saleDetails.Count == 0)
                throw new Exception("At least one product is required.");

            // Validate Invoice Number
            if (string.IsNullOrWhiteSpace(sale.InvoiceNumber))
                throw new Exception("Invoice number is required.");

            // Remove leading and trailing spaces
            sale.InvoiceNumber = sale.InvoiceNumber.Trim();

            // Check Duplicate Invoice Number
            var invoiceExists = await _context.Sales
                .AnyAsync(s => s.InvoiceNumber == sale.InvoiceNumber);

            if (invoiceExists)
                throw new Exception(
                    $"Invoice number '{sale.InvoiceNumber}' already exists.");

            // Validate Customer ID
            if (sale.CustomerId <= 0)
                throw new Exception("Please select a valid customer.");

            // Check whether Customer exists in Database
            var customer = await _unitOfWork.Customers
                .GetByIdAsync(sale.CustomerId);

            if (customer == null)
                throw new Exception(
                    $"Customer ID {sale.CustomerId} not found.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                // Validate all products and quantities
                foreach (var detail in saleDetails)
                {
                    if (detail.Quantity <= 0)
                        throw new Exception(
                            "Product quantity must be greater than zero.");

                    if (!products.ContainsKey(detail.ProductId))
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                }

                // Validate combined quantity for duplicate products
                var groupedItems = saleDetails
                    .GroupBy(x => x.ProductId)
                    .ToList();

                foreach (var group in groupedItems)
                {
                    var product = products[group.Key];
                    var totalQuantity = group.Sum(x => x.Quantity);

                    if (product.StockQuantity < totalQuantity)
                        throw new Exception(
                            $"Insufficient stock for {product.Name}. Available: {product.StockQuantity}, Requested: {totalQuantity}.");
                }

                // Use actual selling price from database
                foreach (var detail in saleDetails)
                {
                    var product = products[detail.ProductId];

                    detail.UnitPrice = product.SellingPrice;
                    detail.TotalPrice = detail.Quantity * detail.UnitPrice;
                }

                // Calculate sale amounts on backend
                sale.TotalAmount = saleDetails.Sum(x => x.TotalPrice);

                if (sale.Discount < 0 || sale.Discount > sale.TotalAmount)
                    throw new Exception("Invalid discount amount.");

                sale.NetAmount = sale.TotalAmount - sale.Discount;

                // Save sale
                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveAsync();

                // Save sale details
                foreach (var detail in saleDetails)
                {
                    detail.SaleId = sale.Id;

                    await _unitOfWork.SaleDetails.AddAsync(detail);
                }

                // Deduct combined quantity from stock
                foreach (var group in groupedItems)
                {
                    products[group.Key].StockQuantity -= group.Sum(x => x.Quantity);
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
        public async Task<bool> AddPaymentAsync(
            int saleId,
            CreateSalePaymentRequestDto request)
        {
            if (saleId <= 0)
                throw new ArgumentException("Invalid sale ID.");

            if (request == null)
                throw new ArgumentException("Payment request is required.");

            if (request.Amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            if (request.PaymentMethod < 1 ||
                request.PaymentMethod > 4)
                throw new ArgumentException(
                    "Invalid payment method.");

            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == saleId);

            if (sale == null)
                return false;

            if (sale.Status != 1)
                throw new ArgumentException(
                    "Payment cannot be added to an inactive sale.");

            var dueAmount = sale.NetAmount - sale.PaidAmount;

            if (dueAmount <= 0)
                throw new ArgumentException(
                    "This sale has no outstanding due.");

            if (request.Amount > dueAmount)
                throw new ArgumentException(
                    $"Payment amount cannot exceed due amount. Due: {dueAmount:0.00}");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var payment = new SalePayment
                {
                    SaleId = saleId,
                    Amount = request.Amount,
                    PaymentMethod = request.PaymentMethod,
                    PaymentDate = DateTime.UtcNow,
                    Notes = request.Notes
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
        public async Task UpdateAsync(Sale sale)
        {
            var existingSale = await _unitOfWork.Sales.GetByIdAsync(sale.Id);

            if (existingSale == null)
                return;

            existingSale.InvoiceNumber = sale.InvoiceNumber;
            existingSale.CustomerId = sale.CustomerId;
            existingSale.SaleDate = sale.SaleDate;
            existingSale.TotalAmount = sale.TotalAmount;
            existingSale.Discount = sale.Discount;
            existingSale.NetAmount = sale.NetAmount;
            existingSale.Notes = sale.Notes;

            await _unitOfWork.SaveAsync();
        }

        // DELETE SALE AND RESTORE STOCK
        public async Task DeleteAsync(int id)
        {
            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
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

                // Restore stock
                foreach (var detail in saleDetails)
                {
                    if (products.TryGetValue(detail.ProductId, out var product))
                    {
                        product.StockQuantity += detail.Quantity;
                    }
                }

                // Delete sale details first
                _context.SaleDetails.RemoveRange(saleDetails);

                // Delete main sale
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
