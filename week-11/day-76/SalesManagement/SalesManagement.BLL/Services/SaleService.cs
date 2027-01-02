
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

            // Get wallet advance adjusted against each sale.
            var advanceAdjustments = await _context.SaleAdvanceAdjustments
                .AsNoTracking()
                .Where(x => saleIds.Contains(x.SaleId))
                .GroupBy(x => x.SaleId)
                .Select(g => new
                {
                    SaleId = g.Key,
                    AdvanceAdjustedAmount = g.Sum(x => x.Amount)
                })
                .ToDictionaryAsync(
                    x => x.SaleId,
                    x => x.AdvanceAdjustedAmount);

            // Get due adjustments from Sale Returns.
            var dueAdjustments = await (
                from credit in _context.CustomerCreditTransactions.AsNoTracking()
                join saleReturn in _context.SaleReturns.AsNoTracking()
                    on credit.SaleReturnId equals (int?)saleReturn.Id
                where saleIds.Contains(saleReturn.SaleId)
                      && credit.TransactionType == 1
                group credit by saleReturn.SaleId into g
                select new
                {
                    SaleId = g.Key,
                    DueAdjustedAmount = g.Sum(x => x.Amount)
                }
            ).ToDictionaryAsync(
                x => x.SaleId,
                x => x.DueAdjustedAmount);

            foreach (var sale in sales)
            {
                sale.AdvanceAdjustedAmount =
                    advanceAdjustments.GetValueOrDefault(sale.Id);

                sale.DueAdjustedAmount =
                    dueAdjustments.GetValueOrDefault(sale.Id);
            }

            // Get sale items.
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

            // Get wallet advance adjusted against this sale.
            sale.AdvanceAdjustedAmount =
                await _context.SaleAdvanceAdjustments
                    .AsNoTracking()
                    .Where(x => x.SaleId == id)
                    .SumAsync(x => (decimal?)x.Amount) ?? 0;

            // Get due adjustment from sale returns.
            sale.DueAdjustedAmount = await (
                from credit in _context.CustomerCreditTransactions.AsNoTracking()
                join saleReturn in _context.SaleReturns.AsNoTracking()
                    on credit.SaleReturnId equals (int?)saleReturn.Id
                where saleReturn.SaleId == id
                      && credit.TransactionType == 1
                select credit.Amount
            ).SumAsync();

            // Get sale items.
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
    List<SaleDetails> saleDetails,
    decimal advanceAmount)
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

            if (sale.CustomerId <= 0)
                throw new InvalidOperationException(
                    "Please select a valid customer.");

            if (advanceAmount < 0)
                throw new InvalidOperationException(
                    "Advance amount cannot be negative.");

            if (decimal.Round(advanceAmount, 2) != advanceAmount)
                throw new InvalidOperationException(
                    "Advance amount cannot have more than 2 decimal places.");

            sale.InvoiceNumber = sale.InvoiceNumber.Trim();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                var invoiceExists = await _context.Sales
                    .AnyAsync(s => s.InvoiceNumber == sale.InvoiceNumber);

                if (invoiceExists)
                    throw new DuplicateInvoiceException(
                        sale.InvoiceNumber);

                // Lock customer row to prevent concurrent wallet changes.
                var customer = await _context.Customers
                    .FromSqlInterpolated($@"
                SELECT *
                FROM [Customers] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Id] = {sale.CustomerId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (customer == null)
                    throw new InvalidOperationException(
                        $"Customer ID {sale.CustomerId} not found.");

                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                if (productIds.Any(id => id <= 0))
                    throw new InvalidOperationException(
                        "Invalid product ID.");

                var products = new Dictionary<int, Product>();

                foreach (var productId in productIds)
                {
                    var product = await _context.Products
                        .FromSqlInterpolated($@"
                    SELECT *
                    FROM [Products] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [Id] = {productId}")
                        .AsTracking()
                        .FirstOrDefaultAsync();

                    if (product != null)
                        products.Add(product.Id, product);
                }

                foreach (var detail in saleDetails)
                {
                    if (detail.Quantity <= 0)
                        throw new InvalidOperationException(
                            "Product quantity must be greater than zero.");

                    if (!products.TryGetValue(
                        detail.ProductId, out var product))
                    {
                        throw new InvalidOperationException(
                            $"Product ID {detail.ProductId} not found.");
                    }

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

                if (advanceAmount > sale.NetAmount)
                    throw new InvalidOperationException(
                        "Advance amount cannot exceed sale net amount.");

                // Calculate current wallet balance.
                var walletTransactions = await _context.CustomerAdvanceTransactions
                    .Where(x => x.CustomerId == sale.CustomerId)
                    .Select(x => new
                    {
                        x.TransactionType,
                        x.Amount
                    })
                    .ToListAsync();

                decimal availableBalance = 0;

                foreach (var item in walletTransactions)
                {
                    switch (item.TransactionType)
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                        case 6:
                        case 8:
                            availableBalance += item.Amount;
                            break;

                        case 3:
                        case 7:
                            availableBalance -= item.Amount;
                            break;

                        default:
                            throw new InvalidOperationException(
                                $"Invalid wallet transaction type: {item.TransactionType}");
                    }
                }

                if (availableBalance < 0)
                    throw new InvalidOperationException(
                        "Customer wallet balance is invalid.");

                if (advanceAmount > availableBalance)
                    throw new InvalidOperationException(
                        $"Insufficient customer advance balance. " +
                        $"Available: {availableBalance:0.00}");

                if (sale.SaleDate == default)
                    sale.SaleDate = DateTime.UtcNow;

                sale.PaidAmount = 0;
                sale.Status = 1;
                sale.CancellationReason = null;
                sale.CancelledAt = null;
                sale.Notes = sale.Notes?.Trim();

                await _unitOfWork.Sales.AddAsync(sale);
                await _unitOfWork.SaveAsync();

                // Save sale details.
                foreach (var detail in saleDetails)
                {
                    detail.SaleId = sale.Id;

                    await _unitOfWork.SaleDetails.AddAsync(detail);
                }

                // Deduct wallet advance and create adjustment history.
                if (advanceAmount > 0)
                {
                    var walletTransaction = new CustomerAdvanceTransaction
                    {
                        CustomerId = sale.CustomerId,
                        TransactionType = 3,
                        Amount = advanceAmount,
                        TransactionDate = DateTime.UtcNow,
                        SaleId = sale.Id,
                        Description =
                            $"Advance adjusted against Sale Invoice: {sale.InvoiceNumber}"
                    };

                    await _context.CustomerAdvanceTransactions.AddAsync(
                        walletTransaction);

                    await _context.SaveChangesAsync();

                    var adjustment = new SaleAdvanceAdjustment
                    {
                        SaleId = sale.Id,
                        CustomerId = sale.CustomerId,
                        CustomerAdvanceTransactionId = walletTransaction.Id,
                        Amount = advanceAmount,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.SaleAdvanceAdjustments.AddAsync(
                        adjustment);
                }

                // Reduce stock and create inventory ledger.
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
                        Remarks =
                            $"Stock reduced for Sale Invoice: {sale.InvoiceNumber}",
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
        public async Task<bool> AddPaymentAsync(
            int saleId,
            CreateSalePaymentRequestDto request)
        {
            if (saleId <= 0)
                throw new InvalidOperationException("Invalid sale ID.");

            if (request == null)
                throw new InvalidOperationException(
                    "Payment request is required.");

            if (request.Amount <= 0)
                throw new InvalidOperationException(
                    "Payment amount must be greater than zero.");

            if (decimal.Round(request.Amount, 2) != request.Amount)
                throw new InvalidOperationException(
                    "Payment amount cannot have more than 2 decimal places.");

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
                // Lock Sale row and read fresh database values.
                var lockedSale = await _context.Sales
                    .FromSqlInterpolated($@"
                SELECT *
                FROM [Sales] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Id] = {saleId}")
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (lockedSale == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Refresh an already tracked Sale entity if one exists.
                var sale = _context.Sales.Local
                    .FirstOrDefault(x => x.Id == saleId);

                if (sale != null)
                {
                    _context.Entry(sale)
                        .CurrentValues.SetValues(lockedSale);
                }
                else
                {
                    sale = lockedSale;
                    _context.Sales.Attach(sale);
                }

                // Validate the latest database status.
                if (sale.Status != 1 && sale.Status != 3)
                    throw new InvalidOperationException(
                        "Payment cannot be added to a cancelled or fully returned sale.");

                var advanceAdjustedAmount =
                    await _context.SaleAdvanceAdjustments
                        .Where(x => x.SaleId == saleId)
                        .SumAsync(x => (decimal?)x.Amount) ?? 0;

                var dueAdjustedAmount = await (
                    from credit in _context.CustomerCreditTransactions
                    join saleReturn in _context.SaleReturns
                        on credit.SaleReturnId equals (int?)saleReturn.Id
                    where saleReturn.SaleId == saleId
                          && credit.TransactionType == 1
                    select credit.Amount
                ).SumAsync();

                var dueAmount = Math.Max(
                    0,
                    sale.NetAmount -
                    sale.PaidAmount -
                    advanceAdjustedAmount -
                    dueAdjustedAmount);

                if (dueAmount <= 0)
                    throw new InvalidOperationException(
                        "This sale has no outstanding due.");

                if (request.Amount > dueAmount)
                    throw new InvalidOperationException(
                        $"Payment amount cannot exceed due amount. Due: {dueAmount:0.00}");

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
                    "Sale invoice, customer, date and financial details cannot be changed after creation.");

            existingSale.Notes = sale.Notes?.Trim();

            await _unitOfWork.SaveAsync();
        }


        public async Task<bool> CancelAsync(
            int saleId,
            CancelSaleRequestDto request)
        {
            if (saleId <= 0)
                throw new InvalidOperationException("Invalid sale ID.");

            if (request == null)
                throw new InvalidOperationException(
                    "Cancellation request is required.");

            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new InvalidOperationException(
                    "Cancellation reason is required.");

            if (request.SettlementType < 1 ||
                request.SettlementType > 4)
            {
                throw new InvalidOperationException(
                    "Invalid cancellation settlement type.");
            }

            if (request.CancellationFee !=
                decimal.Round(
                    request.CancellationFee,
                    2,
                    MidpointRounding.AwayFromZero))
            {
                throw new InvalidOperationException(
                    "Cancellation fee cannot have more than 2 decimal places.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // Lock Sale row and read fresh database values.
                var lockedSale = await _context.Sales
                    .FromSqlInterpolated($@"
                SELECT *
                FROM [Sales] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Id] = {saleId}")
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (lockedSale == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Refresh an already tracked Sale entity if one exists.
                var sale = _context.Sales.Local
                    .FirstOrDefault(x => x.Id == saleId);

                if (sale != null)
                {
                    _context.Entry(sale)
                        .CurrentValues.SetValues(lockedSale);
                }
                else
                {
                    sale = lockedSale;
                    _context.Sales.Attach(sale);
                }

                if (sale.Status != 1)
                    throw new InvalidOperationException(
                        "Only an active sale can be cancelled.");

                // Cancellation is not allowed if return history exists.
                var hasReturnHistory = await _context.SaleReturns
                    .AnyAsync(x => x.SaleId == saleId);

                if (hasReturnHistory)
                    throw new InvalidOperationException(
                        "This sale cannot be cancelled because return history exists.");

                // Lock customer row.
                var customer = await _context.Customers
                    .FromSqlInterpolated($@"
                SELECT *
                FROM [Customers] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Id] = {sale.CustomerId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (customer == null)
                    throw new InvalidOperationException(
                        "Sale customer not found.");

                // Previously adjusted wallet advance.
                var restoredAdvanceAmount =
                    await _context.SaleAdvanceAdjustments
                        .Where(x => x.SaleId == saleId)
                        .SumAsync(x => (decimal?)x.Amount) ?? 0;

                // External payment received.
                var externalPaidAmount = sale.PaidAmount;

                if (sale.NetAmount < 0 ||
                    externalPaidAmount < 0 ||
                    restoredAdvanceAmount < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid sale financial information.");
                }

                if (externalPaidAmount + restoredAdvanceAmount > sale.NetAmount)
                {
                    throw new InvalidOperationException(
                        "External paid amount and adjusted advance cannot exceed sale net amount.");
                }

                // Outstanding due will be voided.
                var voidedDueAmount =
                    sale.NetAmount -
                    externalPaidAmount -
                    restoredAdvanceAmount;

                decimal refundAmount = 0;
                decimal cancellationFee = 0;
                decimal customerCreditAmount = 0;

                switch (request.SettlementType)
                {
                    case 1:
                        // Full Refund
                        if (request.CancellationFee != 0)
                            throw new InvalidOperationException(
                                "Full refund cannot have a cancellation fee.");

                        if (externalPaidAmount <= 0)
                            throw new InvalidOperationException(
                                "Full refund requires an external payment.");

                        refundAmount = externalPaidAmount;
                        break;

                    case 2:
                        // Partial Refund + Cancellation Fee
                        cancellationFee = request.CancellationFee;

                        if (cancellationFee < 0 ||
                            cancellationFee > externalPaidAmount)
                            throw new InvalidOperationException(
                                "Cancellation fee cannot exceed external paid amount.");

                        if (externalPaidAmount <= 0)
                            throw new InvalidOperationException(
                                "Partial refund requires an external payment.");

                        refundAmount =
                            externalPaidAmount - cancellationFee;
                        break;

                    case 3:
                        // Customer Credit
                        if (request.CancellationFee != 0)
                            throw new InvalidOperationException(
                                "Customer credit settlement cannot have a cancellation fee.");

                        if (externalPaidAmount <= 0)
                            throw new InvalidOperationException(
                                "Customer credit requires an external payment.");

                        customerCreditAmount = externalPaidAmount;
                        break;

                    case 4:
                        // No External Payment / Zero Paid Cancellation
                        if (externalPaidAmount != 0)
                            throw new InvalidOperationException(
                                "Zero paid cancellation is only allowed when no external payment was received.");

                        if (request.CancellationFee != 0)
                            throw new InvalidOperationException(
                                "Zero paid cancellation cannot have a cancellation fee.");

                        if (request.RefundPaymentMethod.HasValue)
                            throw new InvalidOperationException(
                                "Refund payment method is not applicable.");

                        break;
                }

                // Validate refund payment method.
                if (refundAmount > 0)
                {
                    if (!request.RefundPaymentMethod.HasValue ||
                        request.RefundPaymentMethod < 1 ||
                        request.RefundPaymentMethod > 4)
                    {
                        throw new InvalidOperationException(
                            "A valid refund payment method is required.");
                    }
                }
                else if (request.RefundPaymentMethod.HasValue)
                {
                    throw new InvalidOperationException(
                        "Refund payment method is not required when refund amount is zero.");
                }

                var cancelledAt = DateTime.UtcNow;

                // Create cancellation audit record first.
                var cancellation = new SaleCancellation
                {
                    SaleId = sale.Id,
                    CustomerId = sale.CustomerId,
                    SettlementType = request.SettlementType,
                    ExternalPaidAmount = externalPaidAmount,
                    RefundAmount = refundAmount,
                    CancellationFee = cancellationFee,
                    CustomerCreditAmount = customerCreditAmount,
                    RestoredAdvanceAmount = restoredAdvanceAmount,
                    VoidedDueAmount = voidedDueAmount,
                    Reason = request.Reason.Trim(),
                    CancelledAt = cancelledAt
                };

                await _context.SaleCancellations.AddAsync(cancellation);
                await _context.SaveChangesAsync();

                // Restore previously consumed wallet advance.
                if (restoredAdvanceAmount > 0)
                {
                    var restoreTransaction =
                        new CustomerAdvanceTransaction
                        {
                            CustomerId = sale.CustomerId,
                            TransactionType = 5,
                            Amount = restoredAdvanceAmount,
                            TransactionDate = cancelledAt,
                            SaleId = sale.Id,
                            SaleCancellationId = cancellation.Id,
                            ReferenceNumber = sale.InvoiceNumber,
                            Description =
                                $"Advance restored due to cancellation of Sale Invoice: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerAdvanceTransactions.AddAsync(
                        restoreTransaction);
                }

                // Customer Credit settlement.
                if (customerCreditAmount > 0)
                {
                    var creditTransaction =
                        new CustomerAdvanceTransaction
                        {
                            CustomerId = sale.CustomerId,
                            TransactionType = 6,
                            Amount = customerCreditAmount,
                            TransactionDate = cancelledAt,
                            SaleId = sale.Id,
                            SaleCancellationId = cancellation.Id,
                            ReferenceNumber = sale.InvoiceNumber,
                            Description =
                                $"Customer credit from cancelled Sale Invoice: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerAdvanceTransactions.AddAsync(
                        creditTransaction);
                }

                // External refund.
                if (refundAmount > 0)
                {
                    var refundTransaction =
                        new CustomerFinancialTransaction
                        {
                            CustomerId = sale.CustomerId,
                            TransactionType = 2,
                            Amount = refundAmount,
                            PaymentMethod = request.RefundPaymentMethod,
                            TransactionDate = cancelledAt,
                            ReferenceNumber = sale.InvoiceNumber,
                            Description =
                                $"Refund for cancelled Sale Invoice: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerFinancialTransactions.AddAsync(
                        refundTransaction);
                }

                // Restore sold inventory.
                var saleDetails = await _context.SaleDetails
                    .Where(x => x.SaleId == saleId)
                    .ToListAsync();

                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                var products = new Dictionary<int, Product>();

                foreach (var productId in productIds)
                {
                    var product = await _context.Products
                        .FromSqlInterpolated($@"
                    SELECT *
                    FROM [Products] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [Id] = {productId}")
                        .AsTracking()
                        .FirstOrDefaultAsync();

                    if (product == null)
                        throw new InvalidOperationException(
                            $"Product ID {productId} not found while restoring stock.");

                    products.Add(productId, product);
                }

                foreach (var group in saleDetails.GroupBy(x => x.ProductId))
                {
                    var product = products[group.Key];

                    var previousStock = product.StockQuantity;
                    var restoredQuantity = group.Sum(x => x.Quantity);
                    var newStock = previousStock + restoredQuantity;

                    product.StockQuantity = newStock;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType = InventoryTransactionType.SaleCancellation,
                        StockType = InventoryStockType.Sellable,
                        QuantityChange = restoredQuantity,
                        PreviousStock = previousStock,
                        NewStock = newStock,
                        Remarks =
                            $"Stock restored due to cancellation of Sale Invoice: {sale.InvoiceNumber}",
                        TransactionDate = cancelledAt
                    };

                    await _context.InventoryTransactions.AddAsync(
                        inventoryTransaction);
                }

                // Cancel the sale without deleting its records.
                sale.Status = 2;
                sale.CancellationReason = request.Reason.Trim();
                sale.CancelledAt = cancelledAt;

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


        // =====================================================
        // SALE RETURN
        // =====================================================

        // CREATE SALE RETURN

        // CREATE SALE RETURN
        public async Task<SaleReturnResponseDto> CreateReturnAsync(
            CreateSaleReturnRequestDto request)
        {
            if (request == null)
                throw new InvalidOperationException(
                    "Return request is required.");

            if (request.SaleId <= 0)
                throw new InvalidOperationException("Invalid sale ID.");

            if (request.Items == null || request.Items.Count == 0)
                throw new InvalidOperationException(
                    "At least one return item is required.");

            if (string.IsNullOrWhiteSpace(request.ReturnReason))
                throw new InvalidOperationException(
                    "Return reason is required.");

            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                throw new InvalidOperationException(
                    "Invalid payment method.");

            if (request.RefundPaidAmount < 0)
                throw new InvalidOperationException(
                    "Refund amount cannot be negative.");

            if (decimal.Round(
                request.RefundPaidAmount,
                2,
                MidpointRounding.AwayFromZero) != request.RefundPaidAmount)
            {
                throw new InvalidOperationException(
                    "Refund amount cannot have more than 2 decimal places.");
            }

            if (request.RefundPaidAmount > 0 &&
                (!request.RefundPaymentMethod.HasValue ||
                 request.RefundPaymentMethod < 1 ||
                 request.RefundPaymentMethod > 4))
            {
                throw new InvalidOperationException(
                    "A valid refund payment method is required when refund amount is greater than zero.");
            }

            if (request.RefundPaidAmount == 0 &&
                request.RefundPaymentMethod.HasValue)
            {
                throw new InvalidOperationException(
                    "Refund payment method must be null when refund amount is zero.");
            }

            if (request.Items.Any(x =>
                x.SaleDetailId <= 0 ||
                x.Quantity <= 0 ||
                decimal.Round(
                    x.Quantity,
                    2,
                    MidpointRounding.AwayFromZero) != x.Quantity ||
                x.Condition < 1 ||
                x.Condition > 2))
            {
                throw new InvalidOperationException(
                    "Invalid return item information. Quantity must be greater than zero and cannot have more than 2 decimal places.");
            }

            if (request.Items
                .GroupBy(x => x.SaleDetailId)
                .Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException(
                    "Duplicate sale detail items are not allowed.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 1. Lock Sale
                var sale = await _context.Sales
                    .FromSqlInterpolated($@"
                SELECT *
                FROM [Sales] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Id] = {request.SaleId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (sale == null)
                    throw new InvalidOperationException("Sale not found.");

                if (sale.Status != 1 && sale.Status != 3)
                    throw new InvalidOperationException(
                        "Only active or partially returned sales can be returned.");

                // Lock customer row before wallet-related operations.
                var customer = await _context.Customers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Customers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {sale.CustomerId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (customer == null)
                    throw new InvalidOperationException(
                        "Sale customer not found.");

                // 2. Load Sale Details
                var saleDetails = await _context.SaleDetails
                    .Where(x => x.SaleId == sale.Id)
                    .ToListAsync();

                if (saleDetails.Count == 0)
                    throw new InvalidOperationException(
                        "No sale details found.");

                var saleDetailDictionary = saleDetails
                    .ToDictionary(x => x.Id);

                // 3. Get Previous Return Quantities
                var previousReturns = await (
                    from detail in _context.SaleReturnDetails.AsNoTracking()
                    join previousReturn in _context.SaleReturns.AsNoTracking()
                        on detail.SaleReturnId equals previousReturn.Id
                    where previousReturn.SaleId == sale.Id
                    group detail by detail.SaleDetailId into g
                    select new
                    {
                        SaleDetailId = g.Key,
                        ReturnedQuantity = g.Sum(x => x.Quantity)
                    }
                ).ToDictionaryAsync(
                    x => x.SaleDetailId,
                    x => x.ReturnedQuantity);

                // 4. Validate Return Quantities
                foreach (var item in request.Items)
                {
                    if (!saleDetailDictionary.TryGetValue(
                        item.SaleDetailId, out var saleDetail))
                    {
                        throw new InvalidOperationException(
                            $"Sale detail ID {item.SaleDetailId} does not belong to this sale.");
                    }

                    var alreadyReturned =
                        previousReturns.GetValueOrDefault(item.SaleDetailId);

                    var remainingQuantity =
                        saleDetail.Quantity - alreadyReturned;

                    if (item.Quantity > remainingQuantity)
                    {
                        throw new InvalidOperationException(
                            $"Cannot return {item.Quantity}. " +
                            $"Remaining returnable quantity: {remainingQuantity:0.00}.");
                    }
                }

                // =====================================================
                // 5. DISCOUNT ALLOCATION
                // =====================================================

                decimal totalReturnAmount = 0;

                var returnCalculations = new List<(
                    CreateSaleReturnItemDto Item,
                    SaleDetails Detail,
                    decimal TotalPrice)>();

                // Allocate the original sale discount across sale details.
                // Cumulative rounding prevents rounding differences
                // from increasing the total allocated discount.
                var orderedSaleDetails = saleDetails
                    .OrderBy(x => x.Id)
                    .ToList();

                var detailDiscounts = new Dictionary<int, decimal>();

                decimal cumulativeGrossAmount = 0;
                decimal cumulativeAllocatedDiscount = 0;

                for (int i = 0; i < orderedSaleDetails.Count; i++)
                {
                    var detail = orderedSaleDetails[i];

                    decimal detailDiscount;

                    if (i == orderedSaleDetails.Count - 1)
                    {
                        // Last detail receives the remaining discount.
                        detailDiscount =
                            sale.Discount - cumulativeAllocatedDiscount;
                    }
                    else
                    {
                        cumulativeGrossAmount += detail.TotalPrice;

                        var cumulativeDiscountTarget = sale.TotalAmount > 0
                            ? Math.Round(
                                (cumulativeGrossAmount / sale.TotalAmount)
                                * sale.Discount,
                                2,
                                MidpointRounding.AwayFromZero)
                            : 0;

                        detailDiscount =
                            cumulativeDiscountTarget -
                            cumulativeAllocatedDiscount;

                        cumulativeAllocatedDiscount =
                            cumulativeDiscountTarget;
                    }

                    if (detailDiscount < 0 ||
                        detailDiscount > detail.TotalPrice)
                    {
                        throw new InvalidOperationException(
                            "Invalid original discount allocation.");
                    }

                    detailDiscounts[detail.Id] = detailDiscount;
                }

                // Get discount already allocated through previous returns.
                var previousDiscounts = await (
                    from returnDetail in _context.SaleReturnDetails.AsNoTracking()
                    join previousReturn in _context.SaleReturns.AsNoTracking()
                        on returnDetail.SaleReturnId equals previousReturn.Id
                    where previousReturn.SaleId == sale.Id
                    group returnDetail by returnDetail.SaleDetailId into g
                    select new
                    {
                        SaleDetailId = g.Key,
                        AllocatedDiscount = g.Sum(x =>
                            (x.UnitPrice * x.Quantity) - x.TotalPrice)
                    }
                ).ToDictionaryAsync(
                    x => x.SaleDetailId,
                    x => x.AllocatedDiscount);

                // Calculate only the additional discount for this return.
                foreach (var item in request.Items)
                {
                    var detail = saleDetailDictionary[item.SaleDetailId];

                    // Match the database decimal(18,2) precision for each
                    // return detail before calculating the aggregate amount.
                    var grossAmount = Math.Round(
                        detail.UnitPrice * item.Quantity,
                        2,
                        MidpointRounding.AwayFromZero);

                    var previouslyReturnedQuantity =
                        previousReturns.GetValueOrDefault(detail.Id);

                    var cumulativeReturnedQuantity =
                        previouslyReturnedQuantity + item.Quantity;

                    var previouslyAllocatedDiscount =
                        previousDiscounts.GetValueOrDefault(detail.Id);

                    var totalDetailDiscount =
                        detailDiscounts[detail.Id];

                    // When the detail is fully returned, allocate its
                    // complete original discount.
                    var cumulativeDiscount =
                        cumulativeReturnedQuantity >= detail.Quantity
                        ? totalDetailDiscount
                        : Math.Round(
                            totalDetailDiscount *
                            cumulativeReturnedQuantity /
                            detail.Quantity,
                            2,
                            MidpointRounding.AwayFromZero);

                    var currentAllocatedDiscount =
                        cumulativeDiscount - previouslyAllocatedDiscount;

                    if (currentAllocatedDiscount < 0 ||
                        currentAllocatedDiscount > grossAmount)
                    {
                        throw new InvalidOperationException(
                            "Invalid discount allocation for sale return.");
                    }

                    var returnAmount = Math.Round(
                        grossAmount - currentAllocatedDiscount,
                        2,
                        MidpointRounding.AwayFromZero);

                    if (returnAmount < 0)
                        throw new InvalidOperationException(
                            "Invalid return amount.");

                    returnCalculations.Add((
                        item,
                        detail,
                        returnAmount));

                    totalReturnAmount += returnAmount;
                }

                totalReturnAmount = Math.Round(
                    totalReturnAmount,
                    2,
                    MidpointRounding.AwayFromZero);

                // =====================================================
                // 6. CUSTOMER DUE ADJUSTMENT
                // =====================================================

                var previousSaleReturnIds = _context.SaleReturns
                    .Where(x => x.SaleId == sale.Id)
                    .Select(x => x.Id);

                var previousDueAdjusted = await
                    _context.CustomerCreditTransactions
                        .Where(x =>
                            x.CustomerId == sale.CustomerId &&
                            x.TransactionType == 1 &&
                            x.SaleReturnId != null &&
                            previousSaleReturnIds.Contains(
                                x.SaleReturnId.Value))
                        .SumAsync(x => (decimal?)x.Amount) ?? 0;

                // Calculate wallet advance already adjusted against this sale.
                var advanceAdjustedAmount =
                    await _context.SaleAdvanceAdjustments
                        .Where(x => x.SaleId == sale.Id)
                        .SumAsync(x => (decimal?)x.Amount) ?? 0;

                // Calculate remaining customer due.
                var remainingDue = Math.Max(
                    0,
                    sale.NetAmount -
                    sale.PaidAmount -
                    advanceAdjustedAmount -
                    previousDueAdjusted);

                // First adjust customer's outstanding due.
                var dueAdjustedAmount = Math.Min(
                    totalReturnAmount,
                    remainingDue);

                // Remaining return amount is the maximum refundable amount.
                var maximumRefundableAmount = Math.Max(
                    0,
                    totalReturnAmount - dueAdjustedAmount);

                // Actual refund cannot exceed maximum refundable amount.
                if (request.RefundPaidAmount > maximumRefundableAmount)
                {
                    throw new InvalidOperationException(
                        "Refund amount cannot exceed the maximum refundable amount. " +
                        $"Maximum refundable amount: {maximumRefundableAmount:0.00}");
                }

                // =====================================================
                // 7. LOCK PRODUCTS FOR ALL RETURNS
                // =====================================================

                var productIds = returnCalculations
                    .Select(x => x.Detail.ProductId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                var lockedProducts = new Dictionary<int, Product>();

                foreach (var productId in productIds)
                {
                    var product = await _context.Products
                        .FromSqlInterpolated($@"
                            SELECT *
                            FROM [Products] WITH (UPDLOCK, HOLDLOCK)
                            WHERE [Id] = {productId}")
                        .AsTracking()
                        .FirstOrDefaultAsync();

                    if (product == null)
                        throw new InvalidOperationException(
                            $"Product ID {productId} not found.");

                    lockedProducts.Add(productId, product);
                }

                // =====================================================
                // 8. CREATE SALE RETURN
                // =====================================================

                var saleReturn = new SaleReturn
                {
                    SaleId = sale.Id,
                    ReturnDate = request.ReturnDate,
                    TotalReturnAmount = totalReturnAmount,
                    PaymentMethod = request.PaymentMethod,
                    ReturnReason = request.ReturnReason.Trim(),
                    Notes = request.Notes?.Trim()
                };

                await _context.SaleReturns.AddAsync(saleReturn);
                await _context.SaveChangesAsync();

                // =====================================================
                // 9. CREATE SALE RETURN DETAILS
                // =====================================================

                var returnDetails = new List<SaleReturnDetail>();

                foreach (var calculation in returnCalculations)
                {
                    var returnDetail = new SaleReturnDetail
                    {
                        SaleReturnId = saleReturn.Id,
                        SaleDetailId = calculation.Detail.Id,
                        ProductId = calculation.Detail.ProductId,
                        Quantity = calculation.Item.Quantity,
                        UnitPrice = calculation.Detail.UnitPrice,
                        TotalPrice = calculation.TotalPrice,
                        Condition = calculation.Item.Condition
                    };

                    returnDetails.Add(returnDetail);
                }

                await _context.SaleReturnDetails.AddRangeAsync(
                    returnDetails);

                // =====================================================
                // 10. RESTORE SELLABLE / DAMAGED STOCK
                // =====================================================

                var stockGroups = returnCalculations
                    .GroupBy(x => new
                    {
                        ProductId = x.Detail.ProductId,
                        Condition = x.Item.Condition
                    });

                foreach (var group in stockGroups)
                {
                    var product = lockedProducts[group.Key.ProductId];

                    var quantity = group.Sum(x => x.Item.Quantity);

                    decimal previousStock;
                    decimal newStock;
                    InventoryStockType stockType;

                    if (group.Key.Condition == 1)
                    {
                        // Normal returned product goes to Sellable Stock.
                        previousStock = product.StockQuantity;
                        newStock = previousStock + quantity;

                        product.StockQuantity = newStock;

                        stockType = InventoryStockType.Sellable;
                    }
                    else
                    {
                        // Damaged returned product goes to Damaged Stock.
                        previousStock = product.DamagedStockQuantity;
                        newStock = previousStock + quantity;

                        product.DamagedStockQuantity = newStock;

                        stockType = InventoryStockType.Damaged;
                    }

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType = InventoryTransactionType.StockIn,
                        StockType = stockType,
                        QuantityChange = quantity,
                        PreviousStock = previousStock,
                        NewStock = newStock,
                        Remarks =
                            $"Stock restored from Sale Return: {sale.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _unitOfWork.Inventory.AddAsync(
                        inventoryTransaction);
                }

                // =====================================================
                // 11. RECORD CUSTOMER DUE ADJUSTMENT
                // =====================================================

                if (dueAdjustedAmount > 0)
                {
                    var creditTransaction =
                        new CustomerCreditTransaction
                        {
                            CustomerId = sale.CustomerId,
                            SaleReturnId = saleReturn.Id,
                            Amount = dueAdjustedAmount,
                            TransactionDate = DateTime.UtcNow,
                            TransactionType = 1,
                            Description =
                                $"Customer due adjusted from Sale Return: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerCreditTransactions.AddAsync(
                        creditTransaction);
                }

                // =====================================================
                // 12. RECORD ACTUAL REFUND PAYMENT
                // =====================================================

                if (request.RefundPaidAmount > 0)
                {
                    var refundTransaction =
                        new CustomerFinancialTransaction
                        {
                            CustomerId = sale.CustomerId,
                            TransactionType = 2,
                            Amount = request.RefundPaidAmount,
                            PaymentMethod = request.RefundPaymentMethod,
                            TransactionDate = DateTime.UtcNow,
                            ReferenceNumber = $"SR-{saleReturn.Id}",
                            Description =
                                $"Refund paid for Sale Return: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerFinancialTransactions.AddAsync(
                        refundTransaction);
                }

                // =====================================================
                // 13. CREDIT REMAINING RETURN AMOUNT TO CUSTOMER WALLET
                // =====================================================

                // Return amount first adjusts customer due.
                // Actual refund is paid externally.
                // The remaining amount becomes customer advance.

                var remainingAdvanceCredit = Math.Round(
                    maximumRefundableAmount - request.RefundPaidAmount,
                    2,
                    MidpointRounding.AwayFromZero);

                if (remainingAdvanceCredit < 0)
                    throw new InvalidOperationException(
                        "Invalid remaining customer advance amount.");

                if (remainingAdvanceCredit > 0)
                {
                    var advanceTransaction =
                        new CustomerAdvanceTransaction
                        {
                            CustomerId = sale.CustomerId,
                            TransactionType = 4,
                            Amount = remainingAdvanceCredit,
                            TransactionDate = DateTime.UtcNow,
                            SaleId = sale.Id,
                            SaleReturnId = saleReturn.Id,
                            ReferenceNumber = $"SR-{saleReturn.Id}",
                            Description =
                                $"Customer advance credited from Sale Return: {sale.InvoiceNumber}"
                        };

                    await _context.CustomerAdvanceTransactions.AddAsync(
                        advanceTransaction);
                }

                // =====================================================
                // 13. UPDATE SALE STATUS
                // =====================================================

                bool allFullyReturned = true;

                foreach (var detail in saleDetails)
                {
                    var previouslyReturned =
                        previousReturns.GetValueOrDefault(detail.Id);

                    var currentReturn = request.Items
                        .Where(x => x.SaleDetailId == detail.Id)
                        .Sum(x => x.Quantity);

                    if (previouslyReturned + currentReturn < detail.Quantity)
                    {
                        allFullyReturned = false;
                        break;
                    }
                }

                sale.Status = allFullyReturned ? 4 : 3;

                // =====================================================
                // 14. SAVE AND COMMIT
                // =====================================================

                await _context.SaveChangesAsync();

                var response = await GetReturnByIdAsync(saleReturn.Id);

                if (response == null)
                    throw new InvalidOperationException(
                        "Sale return response could not be loaded.");

                await transaction.CommitAsync();

                return response;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // GET ALL RETURNS BY SALE ID
        public async Task<IEnumerable<SaleReturnResponseDto>>
            GetReturnsBySaleIdAsync(int saleId)
        {
            if (saleId <= 0)
                throw new InvalidOperationException(
                    "Invalid sale ID.");

            var saleExists = await _context.Sales
                .AnyAsync(x => x.Id == saleId);

            if (!saleExists)
                throw new InvalidOperationException(
                    "Sale not found.");

            var returnIds = await _context.SaleReturns
                .AsNoTracking()
                .Where(x => x.SaleId == saleId)
                .OrderByDescending(x => x.ReturnDate)
                .ThenByDescending(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync();

            var results = new List<SaleReturnResponseDto>();

            foreach (var returnId in returnIds)
            {
                var result = await GetReturnByIdAsync(returnId);

                if (result != null)
                    results.Add(result);
            }

            return results;
        }

        // GET RETURN DETAILS BY RETURN ID
        public async Task<SaleReturnResponseDto?> GetReturnByIdAsync(
            int returnId)
        {
            if (returnId <= 0)
                throw new InvalidOperationException(
                    "Invalid return ID.");

            var result = await (
                from returnRecord in _context.SaleReturns.AsNoTracking()
                join sale in _context.Sales.AsNoTracking()
                    on returnRecord.SaleId equals sale.Id
                join customer in _context.Customers.AsNoTracking()
                    on sale.CustomerId equals customer.Id
                where returnRecord.Id == returnId
                select new SaleReturnResponseDto
                {
                    Id = returnRecord.Id,
                    SaleId = sale.Id,
                    InvoiceNumber = sale.InvoiceNumber,
                    CustomerId = customer.Id,
                    CustomerName = customer.Name,
                    ReturnDate = returnRecord.ReturnDate,
                    TotalReturnAmount = returnRecord.TotalReturnAmount,
                    PaymentMethod = returnRecord.PaymentMethod,
                    ReturnReason = returnRecord.ReturnReason,
                    Notes = returnRecord.Notes
                }
            ).FirstOrDefaultAsync();

            if (result == null)
                return null;

            result.DueAdjustedAmount =
                await _context.CustomerCreditTransactions
                    .Where(x =>
                        x.SaleReturnId == returnId &&
                        x.TransactionType == 1)
                    .SumAsync(x => (decimal?)x.Amount) ?? 0;

            result.Items = await (
                from detail in _context.SaleReturnDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.SaleReturnId == returnId
                select new SaleReturnItemResponseDto
                {
                    Id = detail.Id,
                    SaleDetailId = detail.SaleDetailId,
                    ProductId = detail.ProductId,
                    ProductName = product.Name,
                    ProductCode = product.ProductCode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice,
                    Condition = detail.Condition
                }
            ).ToListAsync();

            return result;
        }
    }
}
