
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
                sale.DueAdjustedAmount =
                    dueAdjustments.GetValueOrDefault(sale.Id);
            }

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

            sale.DueAdjustedAmount = await (
                from credit in _context.CustomerCreditTransactions.AsNoTracking()
                join saleReturn in _context.SaleReturns.AsNoTracking()
                    on credit.SaleReturnId equals (int?)saleReturn.Id
                where saleReturn.SaleId == id
                      && credit.TransactionType == 1
                select credit.Amount
            ).SumAsync();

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
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                var productIds = saleDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                if (productIds.Any(id => id <= 0))
                    throw new InvalidOperationException(
                        "Invalid product ID.");

                var products = new Dictionary<int, Product>();

                foreach (var productId in productIds.OrderBy(id => id))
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

                // Ensure SaleDate is valid.
                if (sale.SaleDate == default)
                {
                    sale.SaleDate = DateTime.UtcNow;
                }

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

                await _context.Entry(sale).ReloadAsync();

                if (sale.Status != 1 && sale.Status != 3)
                    throw new InvalidOperationException(
                        "Payment cannot be added to a cancelled or fully returned sale.");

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
                    dueAdjustedAmount);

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

        // DELETE SALE, RESTORE STOCK AND CREATE INVENTORY LEDGER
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

                await _context.Entry(sale).ReloadAsync();

                if (sale.Status != 1)
                    throw new InvalidOperationException(
                        "Cancelled or returned sales cannot be deleted.");

                var hasPayments = await _context.SalePayments
                    .AnyAsync(p => p.SaleId == id);

                if (hasPayments || sale.PaidAmount > 0)
                    throw new InvalidOperationException(
                        "This sale cannot be deleted because payment history exists.");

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

                var products = new Dictionary<int, Product>();

                foreach (var productId in productIds.OrderBy(id => id))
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

                var groupedItems = saleDetails
                    .GroupBy(sd => sd.ProductId)
                    .ToList();

                foreach (var group in groupedItems)
                {
                    if (!products.TryGetValue(
                        group.Key, out var product))
                    {
                        throw new InvalidOperationException(
                            $"Product ID {group.Key} not found. Sale cannot be deleted.");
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

            if (request.Items.Any(x =>
                x.SaleDetailId <= 0 ||
                x.Quantity <= 0 ||
                x.Condition < 1 ||
                x.Condition > 2))
            {
                throw new InvalidOperationException(
                    "Invalid return item information.");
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

                    var grossAmount =
                        detail.UnitPrice * item.Quantity;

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

                    var returnAmount =
                        grossAmount - currentAllocatedDiscount;

                    if (returnAmount <= 0)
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

                var remainingDue = Math.Max(
                    0,
                    sale.NetAmount -
                    sale.PaidAmount -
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
                // 7. LOCK PRODUCTS FOR NORMAL RETURNS
                // =====================================================

                var normalProductIds = returnCalculations
                    .Where(x => x.Item.Condition == 1)
                    .Select(x => x.Detail.ProductId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                var lockedProducts = new Dictionary<int, Product>();

                foreach (var productId in normalProductIds)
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
                // 10. RESTORE STOCK AND CREATE INVENTORY LEDGER
                // =====================================================

                foreach (var group in returnCalculations
                    .Where(x => x.Item.Condition == 1)
                    .GroupBy(x => x.Detail.ProductId))
                {
                    var product = lockedProducts[group.Key];

                    var previousStock = product.StockQuantity;
                    var quantity = group.Sum(x => x.Item.Quantity);
                    var newStock = previousStock + quantity;

                    product.StockQuantity = newStock;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType = InventoryTransactionType.StockIn,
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

                // Remaining refundable amount stays as customer advance.
                // Sale Return is already credited in Customer Ledger.
                // Therefore, no additional credit transaction is created.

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
