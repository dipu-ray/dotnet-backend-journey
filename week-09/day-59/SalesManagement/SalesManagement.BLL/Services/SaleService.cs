
using Microsoft.EntityFrameworkCore;
using System.Data;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Enums;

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
                    DueAmount = sale.DueAmount,
                    PaymentStatus = sale.PaymentStatus,
                    Notes = sale.Notes,
                    Status = sale.Status,
                    CancellationReason = sale.CancellationReason,
                    CancelledAt = sale.CancelledAt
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

            await PopulatePaymentHistoryAsync(sales);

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
                    DueAmount = s.DueAmount,
                    PaymentStatus = s.PaymentStatus,
                    Notes = s.Notes,
                    Status = s.Status,
                    CancellationReason = s.CancellationReason,
                    CancelledAt = s.CancelledAt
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

            var paymentHistory = await _context.SalePayments
                .AsNoTracking()
                .Where(p => p.SaleId == id)
                .OrderBy(p => p.PaymentDate)
                .Select(p => new SalePaymentResponseDto
                {
                    Id = p.Id,
                    PaymentMethod = p.PaymentMethod,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    Notes = p.Notes
                })
                .ToListAsync();

            sale.Payments = paymentHistory;

            return sale;
        }

        // GET INVOICE BY SALE ID
        public async Task<InvoiceResponseDto?> GetInvoiceByIdAsync(int id)
        {
            var invoice = await (
                from sale in _context.Sales.AsNoTracking()
                join customer in _context.Customers.AsNoTracking()
                    on sale.CustomerId equals customer.Id
                where sale.Id == id
                select new InvoiceResponseDto
                {
                    SaleId = sale.Id,
                    InvoiceNumber = sale.InvoiceNumber,
                    SaleDate = sale.SaleDate,

                    CustomerId = customer.Id,
                    CustomerName = customer.Name,
                    CustomerPhone = customer.Phone,
                    CustomerEmail = customer.Email,
                    CustomerAddress = customer.Address,

                    TotalAmount = sale.TotalAmount,
                    Discount = sale.Discount,
                    NetAmount = sale.NetAmount,
                    PaidAmount = sale.PaidAmount,
                    DueAmount = sale.DueAmount,

                    PaymentStatus = sale.PaymentStatus,
                    Status = sale.Status,
                    Notes = sale.Notes
                }
            ).FirstOrDefaultAsync();

            if (invoice == null)
                return null;

            // GET INVOICE ITEMS
            invoice.Items = await (
                from detail in _context.SaleDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.SaleId == id
                select new InvoiceItemDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductCode = product.ProductCode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice
                }
            ).ToListAsync();

            // GET PAYMENT HISTORY
            invoice.Payments = await _context.SalePayments
                .AsNoTracking()
                .Where(p => p.SaleId == id)
                .OrderBy(p => p.PaymentDate)
                .Select(p => new SalePaymentResponseDto
                {
                    Id = p.Id,
                    PaymentMethod = p.PaymentMethod,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    Notes = p.Notes
                })
                .ToListAsync();

            return invoice;
        }

        // POPULATE PAYMENT HISTORY
        private async Task PopulatePaymentHistoryAsync(
            IEnumerable<SaleResponseDto> sales)
        {
            var saleIds = sales.Select(s => s.Id).ToList();

            if (!saleIds.Any())
                return;

            var payments = await _context.SalePayments
                .AsNoTracking()
                .Where(p => saleIds.Contains(p.SaleId))
                .OrderBy(p => p.PaymentDate)
                .Select(p => new
                {
                    p.SaleId,
                    Payment = new SalePaymentResponseDto
                    {
                        Id = p.Id,
                        PaymentMethod = p.PaymentMethod,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        Notes = p.Notes
                    }
                })
                .ToListAsync();

            foreach (var sale in sales)
            {
                sale.Payments = payments
                    .Where(p => p.SaleId == sale.Id)
                    .Select(p => p.Payment)
                    .ToList();
            }
        }

        // ADD SALE
        public async Task AddAsync(Sale sale)
        {
            if (sale.SaleDate == DateTime.MinValue)
                sale.SaleDate = DateTime.Now;

            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.SaveAsync();
        }

        // ADD SALE WITH DETAILS, PAYMENTS AND STOCK UPDATE
        public async Task AddWithDetailsAsync(
            Sale sale,
            List<SaleDetails> saleDetails,
            List<SalePayment> payments)
        {
            if (saleDetails == null || saleDetails.Count == 0)
                throw new Exception("At least one product is required.");

            payments ??= new List<SalePayment>();

            if (sale.SaleDate == DateTime.MinValue)
                sale.SaleDate = DateTime.Now;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var customerExists = await _context.Customers
                    .AnyAsync(c => c.Id == sale.CustomerId);

                if (!customerExists)
                    throw new Exception("Customer not found.");

                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var detail in saleDetails)
                {
                    if (detail.Quantity <= 0)
                        throw new Exception(
                            "Product quantity must be greater than zero.");

                    if (!products.ContainsKey(detail.ProductId))
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                }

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

                foreach (var detail in saleDetails)
                {
                    var product = products[detail.ProductId];

                    detail.UnitPrice = product.SellingPrice;
                    detail.TotalPrice = detail.Quantity * detail.UnitPrice;
                }

                sale.TotalAmount = saleDetails.Sum(x => x.TotalPrice);

                if (sale.Discount < 0 || sale.Discount > sale.TotalAmount)
                    throw new Exception("Invalid discount amount.");

                sale.NetAmount = sale.TotalAmount - sale.Discount;

                // VALIDATE PAYMENTS
                foreach (var payment in payments)
                {
                    if (!Enum.IsDefined(payment.PaymentMethod))
                        throw new Exception("Invalid payment method.");

                    if (payment.Amount <= 0)
                        throw new Exception(
                            "Payment amount must be greater than zero.");
                }

                var totalPaid = payments.Sum(p => p.Amount);

                if (totalPaid > sale.NetAmount)
                    throw new Exception(
                        "Payment amount cannot exceed sale net amount.");

                var totalCreditPayment = payments
                    .Where(p => p.PaymentMethod ==
                        SalePaymentMethod.CustomerCredit)
                    .Sum(p => p.Amount);

                // VALIDATE CUSTOMER CREDIT BALANCE
                if (totalCreditPayment > 0)
                {
                    var creditBalance = await GetCustomerCreditBalanceAsync(
                        sale.CustomerId);

                    if (totalCreditPayment > creditBalance)
                        throw new Exception(
                            $"Insufficient customer credit. Available: {creditBalance}, Required: {totalCreditPayment}.");
                }

                sale.PaidAmount = totalPaid;

                // SAVE SALE
                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveAsync();

                // SAVE SALE DETAILS
                foreach (var detail in saleDetails)
                {
                    detail.SaleId = sale.Id;
                    await _unitOfWork.SaleDetails.AddAsync(detail);
                }

                // REDUCE STOCK
                foreach (var group in groupedItems)
                {
                    products[group.Key].StockQuantity -=
                        group.Sum(x => x.Quantity);
                }

                // SAVE PAYMENT RECORDS
                foreach (var payment in payments)
                {
                    payment.SaleId = sale.Id;

                    if (payment.PaymentDate == DateTime.MinValue)
                        payment.PaymentDate = DateTime.Now;

                    payment.Notes = payment.Notes?.Trim();

                    _context.SalePayments.Add(payment);

                    // CUSTOMER CREDIT DEBIT LEDGER
                    if (payment.PaymentMethod ==
                        SalePaymentMethod.CustomerCredit)
                    {
                        _context.CustomerCreditTransactions.Add(
                            new CustomerCreditTransaction
                            {
                                CustomerId = sale.CustomerId,
                                SaleReturnId = null,
                                Amount = payment.Amount,
                                TransactionType =
                                    CustomerCreditTransactionType.Debit,
                                TransactionDate = payment.PaymentDate,
                                Description =
                                    $"Customer credit used for sale #{sale.Id}"
                            });
                    }
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // GET CUSTOMER CREDIT BALANCE
        private async Task<decimal> GetCustomerCreditBalanceAsync(
            int customerId)
        {
            return await _context.CustomerCreditTransactions
                .Where(x => x.CustomerId == customerId)
                .SumAsync(x =>
                    x.TransactionType ==
                    CustomerCreditTransactionType.Credit
                        ? x.Amount
                        : -x.Amount);
        }

        // ADD PAYMENT TO EXISTING SALE
        public async Task AddPaymentAsync(
            int saleId,
            SalePayment payment)
        {
            if (payment == null)
                throw new Exception("Payment information is required.");

            if (payment.Amount <= 0)
                throw new Exception(
                    "Payment amount must be greater than zero.");

            if (!Enum.IsDefined(payment.PaymentMethod))
                throw new Exception("Invalid payment method.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var sale = await _context.Sales
                    .FirstOrDefaultAsync(s => s.Id == saleId);

                if (sale == null)
                    throw new Exception("Sale not found.");

                if (sale.Status != SaleStatus.Completed)
                    throw new Exception(
                        "Payment can only be added to completed sales.");

                if (payment.Amount > sale.DueAmount)
                    throw new Exception(
                        $"Payment amount cannot exceed due amount. Current due: {sale.DueAmount}.");

                // CHECK CUSTOMER CREDIT BALANCE
                if (payment.PaymentMethod ==
                    SalePaymentMethod.CustomerCredit)
                {
                    var creditBalance =
                        await GetCustomerCreditBalanceAsync(sale.CustomerId);

                    if (payment.Amount > creditBalance)
                        throw new Exception(
                            $"Insufficient customer credit. Available: {creditBalance}, Required: {payment.Amount}.");
                }

                payment.SaleId = sale.Id;

                if (payment.PaymentDate == DateTime.MinValue)
                    payment.PaymentDate = DateTime.Now;

                payment.Notes = payment.Notes?.Trim();

                // UPDATE PAID AMOUNT
                sale.PaidAmount += payment.Amount;

                // SAVE PAYMENT
                _context.SalePayments.Add(payment);

                // CUSTOMER CREDIT DEBIT LEDGER
                if (payment.PaymentMethod ==
                    SalePaymentMethod.CustomerCredit)
                {
                    _context.CustomerCreditTransactions.Add(
                        new CustomerCreditTransaction
                        {
                            CustomerId = sale.CustomerId,
                            SaleReturnId = null,
                            Amount = payment.Amount,
                            TransactionType =
                                CustomerCreditTransactionType.Debit,
                            TransactionDate = payment.PaymentDate,
                            Description =
                                $"Customer credit used for sale #{sale.Id}"
                        });
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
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
            // Get original database values without EF tracking
            var originalSale = await _context.Sales
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sale.Id);

            if (originalSale == null)
                return;

            if (originalSale.Status != SaleStatus.Completed)
                throw new Exception(
                    "Only completed sales can be updated.");

            // PREVENT CUSTOMER CHANGE AFTER PAYMENT HISTORY
            if (originalSale.CustomerId != sale.CustomerId)
            {
                bool hasPayment = await _context.SalePayments
                    .AnyAsync(p => p.SaleId == sale.Id);

                if (hasPayment || originalSale.PaidAmount > 0)
                    throw new Exception(
                        "Customer cannot be changed because this sale has payment history.");
            }

            // PREVENT NET AMOUNT BELOW PAID AMOUNT
            if (sale.NetAmount < originalSale.PaidAmount)
                throw new Exception(
                    "Net amount cannot be less than the already paid amount.");

            var existingSale = await _unitOfWork.Sales
                .GetByIdAsync(sale.Id);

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

        // CANCEL SALE AND RESTORE STOCK
        public async Task CancelSaleAsync(
            int id,
            string cancellationReason)
        {
            if (string.IsNullOrWhiteSpace(cancellationReason))
                throw new Exception(
                    "Cancellation reason is required.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var sale = await _context.Sales
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (sale == null)
                    throw new Exception("Sale not found.");

                if (sale.Status != SaleStatus.Completed)
                    throw new Exception(
                        "Only completed sales can be cancelled.");

                bool hasReturn = await _context.SaleReturns
                    .AnyAsync(sr => sr.SaleId == id);

                if (hasReturn)
                    throw new Exception(
                        "Sale with return cannot be cancelled.");

                bool hasPayment = await _context.SalePayments
                    .AnyAsync(p => p.SaleId == id);

                if (hasPayment || sale.PaidAmount > 0)
                    throw new Exception(
                        "Sale with payment history cannot be cancelled. Refund or reverse payments first.");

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

                foreach (var detail in saleDetails)
                {
                    if (!products.TryGetValue(
                        detail.ProductId, out var product))
                    {
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                    }

                    product.StockQuantity += detail.Quantity;
                }

                sale.Status = SaleStatus.Cancelled;
                sale.CancellationReason = cancellationReason.Trim();
                sale.CancelledAt = DateTime.Now;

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
