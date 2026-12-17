
using Microsoft.EntityFrameworkCore;
using System.Data;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.Entities;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Enums;

namespace SalesManagement.BLL.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public PurchaseService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // GET ALL PURCHASES
        public async Task<IEnumerable<Purchase>> GetAllAsync()
        {
            return await _unitOfWork.Purchases.GetAllAsync();
        }

        // GET PURCHASE BY ID
        public async Task<Purchase?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Purchases.GetByIdAsync(id);
        }

        // GET ALL PURCHASES WITH SUPPLIER AND PRODUCT DETAILS
        public async Task<IEnumerable<PurchaseResponseDto>>
            GetAllWithDetailsAsync()
        {
            var purchases = await (
                from purchase in _context.Purchases.AsNoTracking()
                join supplier in _context.Suppliers.AsNoTracking()
                    on purchase.SupplierId equals supplier.Id
                select new PurchaseResponseDto
                {
                    Id = purchase.Id,
                    InvoiceNumber = purchase.InvoiceNumber,
                    SupplierId = purchase.SupplierId,
                    SupplierName = supplier.Name,
                    PurchaseDate = purchase.PurchaseDate,
                    TotalAmount = purchase.TotalAmount,
                    Discount = purchase.Discount,
                    NetAmount = purchase.NetAmount,
                    PaidAmount = purchase.PaidAmount,
                    DueAmount = purchase.DueAmount,
                    PaymentStatus = purchase.PaymentStatus,
                    Notes = purchase.Notes,
                    Status = purchase.Status,
                    CancellationReason = purchase.CancellationReason,
                    CancelledAt = purchase.CancelledAt
                }
            ).ToListAsync();

            var purchaseIds = purchases.Select(p => p.Id).ToList();

            var items = await (
                from detail in _context.PurchaseDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where purchaseIds.Contains(detail.PurchaseId)
                select new
                {
                    detail.PurchaseId,
                    Item = new PurchaseDetailResponseDto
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

            foreach (var purchase in purchases)
            {
                purchase.Items = items
                    .Where(x => x.PurchaseId == purchase.Id)
                    .Select(x => x.Item)
                    .ToList();
            }

            await PopulatePaymentHistoryAsync(purchases);

            return purchases;
        }

        // GET SINGLE PURCHASE WITH FULL DETAILS
        public async Task<PurchaseResponseDto?> GetDetailsByIdAsync(int id)
        {
            var purchase = await (
                from p in _context.Purchases.AsNoTracking()
                join supplier in _context.Suppliers.AsNoTracking()
                    on p.SupplierId equals supplier.Id
                where p.Id == id
                select new PurchaseResponseDto
                {
                    Id = p.Id,
                    InvoiceNumber = p.InvoiceNumber,
                    SupplierId = p.SupplierId,
                    SupplierName = supplier.Name,
                    PurchaseDate = p.PurchaseDate,
                    TotalAmount = p.TotalAmount,
                    Discount = p.Discount,
                    NetAmount = p.NetAmount,
                    PaidAmount = p.PaidAmount,
                    DueAmount = p.DueAmount,
                    PaymentStatus = p.PaymentStatus,
                    Notes = p.Notes,
                    Status = p.Status,
                    CancellationReason = p.CancellationReason,
                    CancelledAt = p.CancelledAt
                }
            ).FirstOrDefaultAsync();

            if (purchase == null)
                return null;

            purchase.Items = await (
                from detail in _context.PurchaseDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.PurchaseId == id
                select new PurchaseDetailResponseDto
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

            purchase.Payments = await _context.PurchasePayments
                .AsNoTracking()
                .Where(p => p.PurchaseId == id)
                .OrderBy(p => p.PaymentDate)
                .Select(p => new PurchasePaymentResponseDto
                {
                    Id = p.Id,
                    PaymentMethod = p.PaymentMethod,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    Notes = p.Notes
                })
                .ToListAsync();

            return purchase;
        }

        // GET PURCHASE INVOICE BY ID
        public async Task<PurchaseInvoiceResponseDto?>
            GetInvoiceByIdAsync(int id)
        {
            var invoice = await (
                from purchase in _context.Purchases.AsNoTracking()
                join supplier in _context.Suppliers.AsNoTracking()
                    on purchase.SupplierId equals supplier.Id
                where purchase.Id == id
                select new PurchaseInvoiceResponseDto
                {
                    PurchaseId = purchase.Id,
                    InvoiceNumber = purchase.InvoiceNumber,
                    PurchaseDate = purchase.PurchaseDate,

                    SupplierId = supplier.Id,
                    SupplierName = supplier.Name,
                    SupplierPhone = supplier.Phone,
                    SupplierEmail = supplier.Email,
                    SupplierAddress = supplier.Address,

                    TotalAmount = purchase.TotalAmount,
                    Discount = purchase.Discount,
                    NetAmount = purchase.NetAmount,
                    PaidAmount = purchase.PaidAmount,
                    DueAmount = purchase.DueAmount,
                    PaymentStatus = purchase.PaymentStatus,
                    Status = purchase.Status,
                    Notes = purchase.Notes
                }
            ).FirstOrDefaultAsync();

            if (invoice == null)
                return null;

            invoice.Items = await (
                from detail in _context.PurchaseDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.PurchaseId == id
                select new PurchaseInvoiceItemDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductCode = product.ProductCode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice
                }
            ).ToListAsync();

            invoice.Payments = await _context.PurchasePayments
                .AsNoTracking()
                .Where(p => p.PurchaseId == id)
                .OrderBy(p => p.PaymentDate)
                .Select(p => new PurchasePaymentResponseDto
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
            IEnumerable<PurchaseResponseDto> purchases)
        {
            var purchaseIds = purchases.Select(p => p.Id).ToList();

            if (!purchaseIds.Any())
                return;

            var payments = await _context.PurchasePayments
                .AsNoTracking()
                .Where(p => purchaseIds.Contains(p.PurchaseId))
                .OrderBy(p => p.PaymentDate)
                .Select(p => new
                {
                    p.PurchaseId,
                    Payment = new PurchasePaymentResponseDto
                    {
                        Id = p.Id,
                        PaymentMethod = p.PaymentMethod,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        Notes = p.Notes
                    }
                })
                .ToListAsync();

            foreach (var purchase in purchases)
            {
                purchase.Payments = payments
                    .Where(p => p.PurchaseId == purchase.Id)
                    .Select(p => p.Payment)
                    .ToList();
            }
        }

        // ADD PURCHASE
        // Use AddWithDetailsAsync for normal purchase creation.
        public async Task AddAsync(Purchase purchase)
        {
            throw new NotSupportedException(
                "Use AddWithDetailsAsync to create a purchase with stock and ledger updates.");
        }

        // ADD PURCHASE WITH DETAILS, PAYMENTS AND STOCK UPDATE
        public async Task AddWithDetailsAsync(
            Purchase purchase,
            List<PurchaseDetails> purchaseDetails,
            List<PurchasePayment> payments)
        {
            if (purchaseDetails == null || purchaseDetails.Count == 0)
                throw new Exception("At least one product is required.");

            payments ??= new List<PurchasePayment>();

            if (purchase.PurchaseDate == DateTime.MinValue)
                purchase.PurchaseDate = DateTime.Now;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var supplier = await _context.Suppliers
                    .FirstOrDefaultAsync(s => s.Id == purchase.SupplierId);

                if (supplier == null)
                    throw new Exception("Supplier not found.");

                var productIds = purchaseDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                // PREVENT DUPLICATE PRODUCT LINES
                if (productIds.Count != purchaseDetails.Count)
                    throw new Exception(
                        "Duplicate products are not allowed in one purchase.");

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var detail in purchaseDetails)
                {
                    if (detail.Quantity <= 0)
                        throw new Exception(
                            "Product quantity must be greater than zero.");

                    if (detail.UnitPrice <= 0)
                        throw new Exception(
                            "Purchase unit price must be greater than zero.");

                    if (!products.ContainsKey(detail.ProductId))
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                }

                // CALCULATE ITEM TOTALS
                foreach (var detail in purchaseDetails)
                {
                    detail.TotalPrice =
                        detail.Quantity * detail.UnitPrice;
                }

                purchase.TotalAmount =
                    purchaseDetails.Sum(x => x.TotalPrice);

                if (purchase.Discount < 0 ||
                    purchase.Discount > purchase.TotalAmount)
                {
                    throw new Exception("Invalid discount amount.");
                }

                purchase.NetAmount =
                    purchase.TotalAmount - purchase.Discount;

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

                if (totalPaid > purchase.NetAmount)
                    throw new Exception(
                        "Payment amount cannot exceed purchase net amount.");

                purchase.PaidAmount = totalPaid;
                purchase.Status = PurchaseStatus.Completed;

                // SAVE PURCHASE
                await _unitOfWork.Purchases.AddAsync(purchase);
                await _unitOfWork.SaveAsync();

                // SAVE PURCHASE DETAILS AND UPDATE STOCK
                foreach (var detail in purchaseDetails)
                {
                    detail.PurchaseId = purchase.Id;

                    await _context.PurchaseDetails.AddAsync(detail);

                    var product = products[detail.ProductId];

                    // INCREASE STOCK
                    product.StockQuantity += detail.Quantity;

                    // UPDATE LATEST PURCHASE PRICE
                    product.PurchasePrice = detail.UnitPrice;
                }

                // SUPPLIER CREDIT LEDGER
                // Full net amount increases supplier payable.
                _context.SupplierCreditTransactions.Add(
                    new SupplierCreditTransaction
                    {
                        SupplierId = purchase.SupplierId,
                        PurchaseId = purchase.Id,
                        Amount = purchase.NetAmount,
                        TransactionType =
                            SupplierCreditTransactionType.Credit,
                        TransactionDate = purchase.PurchaseDate,
                        Description =
                            $"Purchase payable created for purchase #{purchase.Id}"
                    });

                // SAVE PAYMENT RECORDS AND SUPPLIER DEBIT LEDGER
                foreach (var payment in payments)
                {
                    payment.PurchaseId = purchase.Id;

                    if (payment.PaymentDate == DateTime.MinValue)
                        payment.PaymentDate = DateTime.Now;

                    payment.Notes = payment.Notes?.Trim();

                    _context.PurchasePayments.Add(payment);

                    _context.SupplierCreditTransactions.Add(
                        new SupplierCreditTransaction
                        {
                            SupplierId = purchase.SupplierId,
                            PurchaseId = null,
                            Amount = payment.Amount,
                            TransactionType =
                                SupplierCreditTransactionType.Debit,
                            TransactionDate = payment.PaymentDate,
                            Description =
                                $"Payment made for purchase #{purchase.Id}"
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

        // ADD PAYMENT TO EXISTING PURCHASE
        public async Task AddPaymentAsync(
            int purchaseId,
            PurchasePayment payment)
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
                var purchase = await _context.Purchases
                    .FirstOrDefaultAsync(p => p.Id == purchaseId);

                if (purchase == null)
                    throw new Exception("Purchase not found.");

                if (purchase.Status != PurchaseStatus.Completed)
                    throw new Exception(
                        "Payment can only be added to completed purchases.");

                if (payment.Amount > purchase.DueAmount)
                    throw new Exception(
                        $"Payment amount cannot exceed due amount. Current due: {purchase.DueAmount}.");

                payment.PurchaseId = purchase.Id;

                if (payment.PaymentDate == DateTime.MinValue)
                    payment.PaymentDate = DateTime.Now;

                payment.Notes = payment.Notes?.Trim();

                purchase.PaidAmount += payment.Amount;

                _context.PurchasePayments.Add(payment);

                // SUPPLIER DEBIT LEDGER
                _context.SupplierCreditTransactions.Add(
                    new SupplierCreditTransaction
                    {
                        SupplierId = purchase.SupplierId,
                        PurchaseId = null,
                        Amount = payment.Amount,
                        TransactionType =
                            SupplierCreditTransactionType.Debit,
                        TransactionDate = payment.PaymentDate,
                        Description =
                            $"Payment made for purchase #{purchase.Id}"
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // UPDATE PURCHASE
        public async Task UpdateAsync(Purchase purchase)
        {
            var originalPurchase = await _context.Purchases
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == purchase.Id);

            if (originalPurchase == null)
                return;

            if (originalPurchase.Status != PurchaseStatus.Completed)
                throw new Exception(
                    "Only completed purchases can be updated.");

            if (purchase.SupplierId != originalPurchase.SupplierId)
                throw new Exception(
                    "Supplier cannot be changed after purchase creation.");

            if (purchase.Discount < 0 ||
                purchase.Discount > originalPurchase.TotalAmount)
            {
                throw new Exception("Invalid discount amount.");
            }

            var newNetAmount =
                originalPurchase.TotalAmount - purchase.Discount;

            if (newNetAmount < originalPurchase.PaidAmount)
                throw new Exception(
                    "Net amount cannot be less than the already paid amount.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var existingPurchase = await _context.Purchases
                    .FirstOrDefaultAsync(p => p.Id == purchase.Id);

                if (existingPurchase == null)
                    return;

                var difference =
                    newNetAmount - existingPurchase.NetAmount;

                existingPurchase.InvoiceNumber = purchase.InvoiceNumber;
                existingPurchase.PurchaseDate = purchase.PurchaseDate;
                existingPurchase.Discount = purchase.Discount;
                existingPurchase.NetAmount = newNetAmount;
                existingPurchase.Notes = purchase.Notes;

                // ADJUST SUPPLIER LEDGER IF NET AMOUNT CHANGES
                if (difference > 0)
                {
                    _context.SupplierCreditTransactions.Add(
                        new SupplierCreditTransaction
                        {
                            SupplierId = existingPurchase.SupplierId,
                            PurchaseId = existingPurchase.Id,
                            Amount = difference,
                            TransactionType =
                                SupplierCreditTransactionType.Credit,
                            TransactionDate = DateTime.Now,
                            Description =
                                $"Purchase amount increased for purchase #{existingPurchase.Id}"
                        });
                }
                else if (difference < 0)
                {
                    _context.SupplierCreditTransactions.Add(
                        new SupplierCreditTransaction
                        {
                            SupplierId = existingPurchase.SupplierId,
                            PurchaseId = null,
                            Amount = Math.Abs(difference),
                            TransactionType =
                                SupplierCreditTransactionType.Debit,
                            TransactionDate = DateTime.Now,
                            Description =
                                $"Purchase amount decreased for purchase #{existingPurchase.Id}"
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

        // CANCEL PURCHASE AND RESTORE STOCK
        public async Task CancelPurchaseAsync(
            int id,
            string cancellationReason)
        {
            if (string.IsNullOrWhiteSpace(cancellationReason))
                throw new Exception(
                    "Cancellation reason is required.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var purchase = await _context.Purchases
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (purchase == null)
                    throw new Exception("Purchase not found.");

                if (purchase.Status != PurchaseStatus.Completed)
                    throw new Exception(
                        "Only completed purchases can be cancelled.");

                bool hasPayment = await _context.PurchasePayments
                    .AnyAsync(p => p.PurchaseId == id);

                if (hasPayment || purchase.PaidAmount > 0)
                    throw new Exception(
                        "Purchase with payment history cannot be cancelled. Reverse payments first.");

                var purchaseDetails = await _context.PurchaseDetails
                    .Where(pd => pd.PurchaseId == id)
                    .ToListAsync();

                var productIds = purchaseDetails
                    .Select(pd => pd.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var detail in purchaseDetails)
                {
                    if (!products.TryGetValue(
                        detail.ProductId, out var product))
                    {
                        throw new Exception(
                            $"Product ID {detail.ProductId} not found.");
                    }

                    if (product.StockQuantity < detail.Quantity)
                    {
                        throw new Exception(
                            $"Cannot cancel purchase. Insufficient current stock for {product.Name}.");
                    }

                    product.StockQuantity -= detail.Quantity;

                    // RESTORE PRICE FROM THE LATEST OTHER COMPLETED PURCHASE
                    var previousPrice = await (
                        from previousDetail in _context.PurchaseDetails
                        join previousPurchase in _context.Purchases
                            on previousDetail.PurchaseId equals previousPurchase.Id
                        where previousDetail.ProductId == detail.ProductId
                              && previousPurchase.Id != id
                              && previousPurchase.Status == PurchaseStatus.Completed
                        orderby previousPurchase.PurchaseDate descending,
                                previousPurchase.Id descending
                        select (decimal?)previousDetail.UnitPrice
                    ).FirstOrDefaultAsync();

                    if (previousPrice.HasValue)
                        product.PurchasePrice = previousPrice.Value;
                }

                // REVERSE SUPPLIER PAYABLE
                _context.SupplierCreditTransactions.Add(
                    new SupplierCreditTransaction
                    {
                        SupplierId = purchase.SupplierId,
                        PurchaseId = null,
                        Amount = purchase.NetAmount,
                        TransactionType =
                            SupplierCreditTransactionType.Debit,
                        TransactionDate = DateTime.Now,
                        Description =
                            $"Purchase cancellation reversal for purchase #{purchase.Id}"
                    });

                purchase.Status = PurchaseStatus.Cancelled;
                purchase.CancellationReason =
                    cancellationReason.Trim();
                purchase.CancelledAt = DateTime.Now;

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
