
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        private readonly ISupplierService _supplierService;

        public PurchaseService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context,
            ISupplierService supplierService)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _supplierService = supplierService;
        }

        // =====================================
        // Get All Purchases
        // =====================================

        public async Task<IEnumerable<PurchaseResponseDto>> GetAllAsync()
        {
            var purchases = await _context.Purchases
                .AsNoTracking()
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            var result = new List<PurchaseResponseDto>();

            foreach (var purchase in purchases)
            {
                result.Add(await MapPurchaseAsync(purchase));
            }

            return result;
        }

        // =====================================
        // Get Purchase By ID
        // =====================================

        public async Task<PurchaseResponseDto?> GetByIdAsync(int id)
        {
            var purchase = await _context.Purchases
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null)
                return null;

            return await MapPurchaseAsync(purchase);
        }

        // =====================================
        // Create Purchase
        // =====================================

        public async Task<PurchaseResponseDto> CreateAsync(
            CreatePurchaseRequestDto request)
        {
            if (request == null)
                throw new ArgumentException(
                    "Purchase request is required.");

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
                throw new ArgumentException(
                    "Invoice number is required.");

            if (request.SupplierId <= 0)
                throw new ArgumentException(
                    "Valid supplier is required.");

            if (request.PurchaseDate == default)
                throw new ArgumentException(
                    "Valid purchase date is required.");

            if (request.Items == null || !request.Items.Any())
                throw new ArgumentException(
                    "At least one purchase item is required.");

            if (request.Discount < 0)
                throw new ArgumentException(
                    "Discount cannot be negative.");

            if (request.PaidAmount < 0)
                throw new ArgumentException(
                    "Paid amount cannot be negative.");

            if (request.AdvanceAdjustedAmount < 0)
                throw new ArgumentException(
                    "Advance adjusted amount cannot be negative.");

            var invoiceNumber = request.InvoiceNumber.Trim();

            foreach (var item in request.Items)
            {
                if (item.ProductId <= 0)
                    throw new ArgumentException(
                        "Invalid product ID.");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Purchase quantity must be greater than zero.");

                if (item.UnitPrice <= 0)
                    throw new ArgumentException(
                        "Purchase unit price must be greater than zero.");
            }

            var requestedProducts = request.Items
                .GroupBy(i => i.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(i => i.Quantity));

            var totalAmount = request.Items.Sum(
                i => i.Quantity * i.UnitPrice);

            if (request.Discount > totalAmount)
                throw new ArgumentException(
                    "Discount cannot exceed total amount.");

            var netAmount = totalAmount - request.Discount;

            if (request.PaidAmount + request.AdvanceAdjustedAmount
                > netAmount)
            {
                throw new ArgumentException(
                    "Paid amount and advance adjusted amount cannot exceed net amount.");
            }

            var dueAmount = netAmount
                - request.PaidAmount
                - request.AdvanceAdjustedAmount;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 1. Check Duplicate Invoice Number

                var invoiceExists = await _context.Purchases
                    .AnyAsync(p => p.InvoiceNumber == invoiceNumber);

                if (invoiceExists)
                    throw new ArgumentException(
                        "Invoice number already exists.");

                // 2. Lock Supplier Row

                var supplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {request.SupplierId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    throw new ArgumentException(
                        "Supplier not found.");

                // 3. Lock Product Rows

                var products = new Dictionary<int, Product>();

                foreach (var productId in requestedProducts.Keys.OrderBy(id => id))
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

                if (products.Count != requestedProducts.Count)
                    throw new ArgumentException(
                        "One or more products were not found.");

                // 4. Check Supplier Available Advance

                var supplierLedger = await _supplierService.GetLedgerAsync(
                    request.SupplierId);

                if (supplierLedger == null)
                    throw new ArgumentException(
                        "Supplier ledger not found.");

                if (request.AdvanceAdjustedAmount >
                    supplierLedger.ClosingAdvance)
                {
                    throw new ArgumentException(
                        $"Advance adjustment cannot exceed available supplier advance: {supplierLedger.ClosingAdvance}.");
                }

                // 5. Create Purchase

                var purchase = new Purchase
                {
                    InvoiceNumber = invoiceNumber,
                    SupplierId = request.SupplierId,

                    // Convert timezone-aware input to UTC before saving.
                    PurchaseDate = request.PurchaseDate.UtcDateTime,

                    TotalAmount = totalAmount,
                    Discount = request.Discount,
                    NetAmount = netAmount,
                    PaidAmount = request.PaidAmount,
                    AdvanceAdjustedAmount =
                        request.AdvanceAdjustedAmount,
                    Notes = request.Notes,
                    Status = 1
                };

                await _context.Purchases.AddAsync(purchase);
                await _context.SaveChangesAsync();

                // 6. Create Purchase Details

                foreach (var item in request.Items)
                {
                    var detail = new PurchaseDetail
                    {
                        PurchaseId = purchase.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.Quantity * item.UnitPrice
                    };

                    await _context.PurchaseDetails.AddAsync(detail);
                }

                // 7. Increase Product Stock

                foreach (var item in requestedProducts)
                {
                    var product = products[item.Key];

                    var previousStock = product.StockQuantity;

                    product.StockQuantity += item.Value;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType =
                            InventoryTransactionType.StockIn,
                        QuantityChange = item.Value,
                        PreviousStock = previousStock,
                        NewStock = product.StockQuantity,
                        Remarks =
                            $"Purchase stock-in: {purchase.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _context.InventoryTransactions.AddAsync(
                        inventoryTransaction);
                }

                // 8. Record Actual Supplier Payment

                if (request.PaidAmount > 0)
                {
                    var payment = new PurchasePayment
                    {
                        PurchaseId = purchase.Id,
                        PaymentMethod = request.PaymentMethod,
                        Amount = request.PaidAmount,
                        PaymentDate = DateTime.UtcNow,
                        Notes = request.PaymentNotes
                    };

                    await _context.PurchasePayments.AddAsync(payment);

                    var paymentTransaction =
                        new SupplierCreditTransaction
                        {
                            SupplierId = request.SupplierId,
                            PurchaseId = purchase.Id,
                            Amount = request.PaidAmount,
                            TransactionType = 2,
                            TransactionDate = DateTime.UtcNow,
                            Description =
                                $"Payment made for purchase #{purchase.InvoiceNumber}"
                        };

                    await _context.SupplierCreditTransactions.AddAsync(
                        paymentTransaction);
                }

                // 9. Record Remaining Supplier Payable

                if (dueAmount > 0)
                {
                    var creditTransaction =
                        new SupplierCreditTransaction
                        {
                            SupplierId = request.SupplierId,
                            PurchaseId = purchase.Id,
                            Amount = dueAmount,
                            TransactionType = 1,
                            TransactionDate = DateTime.UtcNow,
                            Description =
                                $"Credit created from purchase #{purchase.InvoiceNumber}"
                        };

                    await _context.SupplierCreditTransactions.AddAsync(
                        creditTransaction);
                }

                // 10. Save and Commit

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByIdAsync(purchase.Id)
                    ?? throw new Exception(
                        "Purchase created but could not be retrieved.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================
        // Add Additional Purchase Payment
        // =====================================

        public async Task<bool> AddPaymentAsync(
            int purchaseId,
            CreatePurchasePaymentRequestDto request)
        {
            if (purchaseId <= 0)
                throw new ArgumentException(
                    "Invalid purchase ID.");

            if (request == null)
                throw new ArgumentException(
                    "Payment request is required.");

            if (request.Amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            if (request.PaymentMethod < 1 ||
                request.PaymentMethod > 4)
            {
                throw new ArgumentException(
                    "Invalid payment method. Use 1 for Cash, 2 for Bank, 3 for bKash or 4 for Nagad.");
            }

            // 1. Get Supplier ID Without Tracking

            var supplierId = await _context.Purchases
                .AsNoTracking()
                .Where(p => p.Id == purchaseId)
                .Select(p => (int?)p.SupplierId)
                .FirstOrDefaultAsync();

            if (supplierId == null)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 2. Lock Supplier Row

                var supplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {supplierId.Value}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    throw new ArgumentException(
                        "Supplier not found.");

                // 3. Lock Purchase Row

                var purchase = await _context.Purchases
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Purchases] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {purchaseId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (purchase == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // 4. Verify Supplier Relationship

                if (purchase.SupplierId != supplierId.Value)
                    throw new InvalidOperationException(
                        "Purchase supplier information changed. Please retry.");

                // 5. Validate Purchase Status

                if (purchase.Status != 1)
                    throw new ArgumentException(
                        "Payment cannot be added to a cancelled purchase.");

                // 6. Calculate Current Due Amount

                var previousReturnDueAdjustedAmount =
                    await _context.PurchaseReturns
                        .AsNoTracking()
                        .Where(r => r.PurchaseId == purchase.Id)
                        .SumAsync(r => (decimal?)r.DueAdjustedAmount) ?? 0m;

                var dueAmount = purchase.NetAmount
                    - purchase.PaidAmount
                    - purchase.AdvanceAdjustedAmount
                    - previousReturnDueAdjustedAmount;

                if (dueAmount < 0)
                    throw new InvalidOperationException(
                        "Purchase due calculation is invalid.");

                if (dueAmount <= 0)
                    throw new ArgumentException(
                        "This purchase has no remaining due amount.");

                if (request.Amount > dueAmount)
                    throw new ArgumentException(
                        $"Payment cannot exceed due amount: {dueAmount}.");

                // 7. Create Purchase Payment

                var payment = new PurchasePayment
                {
                    PurchaseId = purchase.Id,
                    PaymentMethod = request.PaymentMethod,
                    Amount = request.Amount,
                    PaymentDate = DateTime.UtcNow,
                    Notes = request.Notes
                };

                await _context.PurchasePayments.AddAsync(payment);

                // 8. Update Purchase Paid Amount

                purchase.PaidAmount += request.Amount;

                // 9. Record Supplier Ledger Transaction

                var creditTransaction =
                    new SupplierCreditTransaction
                    {
                        SupplierId = purchase.SupplierId,
                        PurchaseId = purchase.Id,
                        Amount = request.Amount,
                        TransactionType = 2,
                        TransactionDate = DateTime.UtcNow,
                        Description =
                            $"Payment made for purchase #{purchase.InvoiceNumber}"
                    };

                await _context.SupplierCreditTransactions.AddAsync(
                    creditTransaction);

                // 10. Save and Commit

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

        // =====================================
        // Cancel Purchase
        // =====================================

        public async Task<bool> CancelAsync(
            int purchaseId,
            CancelPurchaseRequestDto request)
        {
            if (purchaseId <= 0)
                throw new ArgumentException(
                    "Invalid purchase ID.");

            if (request == null)
                throw new ArgumentException(
                    "Cancellation request is required.");

            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException(
                    "Cancellation reason is required.");

            if (request.SettlementType != 1 &&
                request.SettlementType != 2)
            {
                throw new ArgumentException(
                    "Invalid settlement type. Use 1 for Refund or 2 for Supplier Advance.");
            }

            // 1. Get Supplier ID Without Tracking

            var supplierId = await _context.Purchases
                .AsNoTracking()
                .Where(p => p.Id == purchaseId)
                .Select(p => (int?)p.SupplierId)
                .FirstOrDefaultAsync();

            if (supplierId == null)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 2. Lock Supplier Row

                var supplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {supplierId.Value}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    throw new ArgumentException(
                        "Supplier not found.");

                // 3. Lock Purchase Row

                var purchase = await _context.Purchases
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Purchases] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {purchaseId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (purchase == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                if (purchase.SupplierId != supplierId.Value)
                    throw new InvalidOperationException(
                        "Purchase supplier information changed. Please retry.");

                // 4. Validate Purchase Status

                if (purchase.Status != 1)
                    throw new ArgumentException(
                        "This purchase is already cancelled.");

                // A purchase with return history cannot be cancelled.

                var hasReturnHistory = await _context.PurchaseReturns
                    .AsNoTracking()
                    .AnyAsync(r => r.PurchaseId == purchase.Id);

                if (hasReturnHistory)
                    throw new ArgumentException(
                        "A purchase with return history cannot be cancelled.");

                // 5. Calculate Remaining Due Amount

                var dueAmount = purchase.NetAmount
                    - purchase.PaidAmount
                    - purchase.AdvanceAdjustedAmount;

                if (dueAmount < 0)
                    throw new ArgumentException(
                        "Purchase payment data is invalid.");

                // 6. Load Purchase Details

                var purchaseDetails = await _context.PurchaseDetails
                    .AsNoTracking()
                    .Where(d => d.PurchaseId == purchaseId)
                    .ToListAsync();

                if (!purchaseDetails.Any())
                    throw new ArgumentException(
                        "Purchase details not found.");

                var productQuantities = purchaseDetails
                    .GroupBy(d => d.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(d => d.Quantity));

                // 7. Lock Product Rows

                var products = new Dictionary<int, Product>();

                foreach (var productId in productQuantities.Keys.OrderBy(id => id))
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

                if (products.Count != productQuantities.Count)
                    throw new ArgumentException(
                        "One or more purchased products were not found.");

                // 8. Validate Current Product Stock

                foreach (var item in productQuantities)
                {
                    var product = products[item.Key];

                    if (product.StockQuantity < item.Value)
                    {
                        throw new ArgumentException(
                            $"Cannot cancel purchase. Insufficient stock for product: {product.Name}. Current stock: {product.StockQuantity}, required: {item.Value}.");
                    }
                }

                // 9. Reverse Product Stock

                foreach (var item in productQuantities)
                {
                    var product = products[item.Key];

                    var previousStock = product.StockQuantity;

                    product.StockQuantity -= item.Value;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType =
                            InventoryTransactionType.StockOut,
                        QuantityChange = -item.Value,
                        PreviousStock = previousStock,
                        NewStock = product.StockQuantity,
                        Remarks =
                            $"Purchase cancellation: {purchase.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _context.InventoryTransactions.AddAsync(
                        inventoryTransaction);
                }

                // 10. Reverse Remaining Supplier Payable

                if (dueAmount > 0)
                {
                    var payableReversal =
                        new SupplierCreditTransaction
                        {
                            SupplierId = purchase.SupplierId,
                            PurchaseId = purchase.Id,
                            Amount = dueAmount,
                            TransactionType = 3,
                            TransactionDate = DateTime.UtcNow,
                            Description =
                                $"Purchase payable reversed due to cancellation #{purchase.InvoiceNumber}"
                        };

                    await _context.SupplierCreditTransactions.AddAsync(
                        payableReversal);
                }

                // 11. Settle Actual Paid Amount

                if (purchase.PaidAmount > 0)
                {
                    var settlementTransaction =
                        new SupplierCreditTransaction
                        {
                            SupplierId = purchase.SupplierId,
                            PurchaseId = purchase.Id,
                            Amount = purchase.PaidAmount,
                            TransactionType =
                                request.SettlementType == 1 ? 4 : 5,
                            TransactionDate = DateTime.UtcNow,
                            Description =
                                request.SettlementType == 1
                                ? $"Refund received from supplier for cancelled purchase #{purchase.InvoiceNumber}"
                                : $"Supplier advance created from cancelled purchase #{purchase.InvoiceNumber}"
                        };

                    await _context.SupplierCreditTransactions.AddAsync(
                        settlementTransaction);
                }

                // Previously adjusted advance is restored
                // by Supplier Ledger using Purchase.AdvanceAdjustedAmount.

                // 12. Update Purchase Cancellation Info

                purchase.Status = 2;
                purchase.CancellationReason = request.Reason.Trim();
                purchase.CancelledAt = DateTime.UtcNow;
                purchase.SettlementType = request.SettlementType;

                // 13. Save and Commit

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

        // =====================================
        // Get Purchase Returns By Purchase ID
        // =====================================

        public async Task<IEnumerable<PurchaseReturnResponseDto>>
            GetReturnsByPurchaseIdAsync(int purchaseId)
        {
            if (purchaseId <= 0)
                throw new ArgumentException(
                    "Invalid purchase ID.");

            var purchaseExists = await _context.Purchases
                .AnyAsync(p => p.Id == purchaseId);

            if (!purchaseExists)
                throw new ArgumentException(
                    "Purchase not found.");

            var returns = await _context.PurchaseReturns
                .AsNoTracking()
                .Where(r => r.PurchaseId == purchaseId)
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();

            var result = new List<PurchaseReturnResponseDto>();

            foreach (var purchaseReturn in returns)
            {
                result.Add(
                    await MapPurchaseReturnAsync(purchaseReturn));
            }

            return result;
        }

        // =====================================
        // Create Purchase Return
        // =====================================

        public async Task<PurchaseReturnResponseDto> CreateReturnAsync(
            CreatePurchaseReturnRequestDto request)
        {
            if (request == null)
                throw new ArgumentException(
                    "Purchase return request is required.");

            if (request.PurchaseId <= 0)
                throw new ArgumentException(
                    "Valid purchase ID is required.");

            if (request.SettlementType != 1 &&
                request.SettlementType != 2)
            {
                throw new ArgumentException(
                    "Invalid settlement type. Use 1 for Refund or 2 for Supplier Credit.");
            }

            if (string.IsNullOrWhiteSpace(request.ReturnReason))
                throw new ArgumentException(
                    "Return reason is required.");

            if (request.Items == null || !request.Items.Any())
                throw new ArgumentException(
                    "At least one return item is required.");

            var returnDate = request.ReturnDate?.UtcDateTime ?? DateTime.UtcNow;

            if (returnDate > DateTime.UtcNow.AddMinutes(5))
                throw new ArgumentException(
                    "Return date cannot be in the future.");

            foreach (var item in request.Items)
            {
                if (item.PurchaseDetailId <= 0)
                    throw new ArgumentException(
                        "Invalid purchase detail ID.");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Return quantity must be greater than zero.");

                if (item.Condition != 1 && item.Condition != 2)
                    throw new ArgumentException(
                        "Invalid product condition. Use 1 for Normal or 2 for Damaged.");
            }

            // =====================================
            // 1. Validate Duplicate Purchase Details
            // =====================================

            var duplicateItems = request.Items
                .GroupBy(i => i.PurchaseDetailId)
                .Where(g => g.Select(x => x.Condition)
                    .Distinct()
                    .Count() > 1)
                .ToList();

            if (duplicateItems.Any())
            {
                throw new ArgumentException(
                    "The same purchase detail cannot have multiple product conditions in one return request.");
            }

            // =====================================
            // 2. Group Requested Items
            // =====================================

            var requestedItems = request.Items
                .GroupBy(i => i.PurchaseDetailId)
                .Select(g => new
                {
                    PurchaseDetailId = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    Condition = g.First().Condition
                })
                .ToList();

            // =====================================
            // 3. Get Supplier ID Without Tracking
            // =====================================

            var supplierId = await _context.Purchases
                .AsNoTracking()
                .Where(p => p.Id == request.PurchaseId)
                .Select(p => (int?)p.SupplierId)
                .FirstOrDefaultAsync();

            if (supplierId == null)
                throw new ArgumentException(
                    "Purchase not found.");

            // =====================================
            // 4. Begin Transaction
            // =====================================

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // =====================================
                // 5. Lock Supplier Row
                // =====================================

                var supplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {supplierId.Value}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    throw new ArgumentException(
                        "Supplier not found.");

                // =====================================
                // 6. Lock Purchase Row
                // =====================================

                var purchase = await _context.Purchases
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Purchases] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {request.PurchaseId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (purchase == null)
                    throw new ArgumentException(
                        "Purchase not found.");

                if (purchase.SupplierId != supplierId.Value)
                    throw new InvalidOperationException(
                        "Purchase supplier information changed. Please retry.");

                // =====================================
                // 7. Validate Purchase Status
                // =====================================

                if (purchase.Status != 1)
                    throw new ArgumentException(
                        "Return cannot be created for a cancelled purchase.");

                // =====================================
                // 8. Load Original Purchase Details
                // =====================================

                var detailIds = requestedItems
                    .Select(x => x.PurchaseDetailId)
                    .ToList();

                var purchaseDetails = await _context.PurchaseDetails
                    .AsNoTracking()
                    .Where(d =>
                        d.PurchaseId == request.PurchaseId &&
                        detailIds.Contains(d.Id))
                    .ToListAsync();

                if (purchaseDetails.Count != requestedItems.Count)
                    throw new ArgumentException(
                        "One or more purchase details do not belong to this purchase.");

                var detailDictionary = purchaseDetails
                    .ToDictionary(d => d.Id);

                // =====================================
                // 9. Check Previously Returned Quantities
                // =====================================

                var previousReturns = await _context.PurchaseReturnDetails
                    .AsNoTracking()
                    .Where(d => detailIds.Contains(d.PurchaseDetailId))
                    .GroupBy(d => d.PurchaseDetailId)
                    .Select(g => new
                    {
                        PurchaseDetailId = g.Key,
                        ReturnedQuantity = g.Sum(x => x.Quantity)
                    })
                    .ToDictionaryAsync(
                        x => x.PurchaseDetailId,
                        x => x.ReturnedQuantity);

                // =====================================
                // 10. Validate Remaining Returnable Quantity
                // =====================================

                foreach (var item in requestedItems)
                {
                    var detail = detailDictionary[item.PurchaseDetailId];

                    var alreadyReturned =
                        previousReturns.GetValueOrDefault(
                            item.PurchaseDetailId, 0);

                    var remainingQuantity =
                        detail.Quantity - alreadyReturned;

                    if (item.Quantity > remainingQuantity)
                    {
                        throw new ArgumentException(
                            $"Cannot return {item.Quantity}. Remaining returnable quantity for Purchase Detail {detail.Id}: {remainingQuantity}.");
                    }
                }

                // =====================================
                // 11. Group Return Quantities By Product
                // =====================================

                var productQuantities = requestedItems
                    .Join(
                        purchaseDetails,
                        requested => requested.PurchaseDetailId,
                        detail => detail.Id,
                        (requested, detail) => new
                        {
                            detail.ProductId,
                            requested.Quantity
                        })
                    .GroupBy(x => x.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.Quantity));

                // =====================================
                // 12. Lock Product Rows
                // =====================================

                var products = new Dictionary<int, Product>();

                foreach (var productId in productQuantities.Keys.OrderBy(id => id))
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

                if (products.Count != productQuantities.Count)
                    throw new ArgumentException(
                        "One or more return products were not found.");

                // =====================================
                // 13. Validate Current Product Stock
                // =====================================

                foreach (var item in productQuantities)
                {
                    var product = products[item.Key];

                    if (product.StockQuantity < item.Value)
                    {
                        throw new ArgumentException(
                            $"Cannot return product {product.Name}. Current stock: {product.StockQuantity}, return quantity: {item.Value}.");
                    }
                }

                // =====================================
                // 14. Calculate Return Amount
                // =====================================

                var grossReturnAmount = requestedItems.Sum(item =>
                {
                    var detail = detailDictionary[item.PurchaseDetailId];

                    return item.Quantity * detail.UnitPrice;
                });

                decimal discountRatio = purchase.TotalAmount > 0
                    ? purchase.Discount / purchase.TotalAmount
                    : 0;

                var totalReturnAmount = Math.Round(
                    grossReturnAmount * (1 - discountRatio),
                    2,
                    MidpointRounding.AwayFromZero);

                if (totalReturnAmount <= 0)
                    throw new ArgumentException(
                        "Purchase return amount must be greater than zero.");

                // =====================================
                // 15. Calculate Purchase-Specific Due Adjustment
                // =====================================

                var previousReturnDueAdjustedAmount =
                    await _context.PurchaseReturns
                        .AsNoTracking()
                        .Where(r => r.PurchaseId == purchase.Id)
                        .SumAsync(r => (decimal?)r.DueAdjustedAmount) ?? 0m;

                var currentDueAmount = purchase.NetAmount
                    - purchase.PaidAmount
                    - purchase.AdvanceAdjustedAmount
                    - previousReturnDueAdjustedAmount;

                if (currentDueAmount < 0)
                    throw new InvalidOperationException(
                        "Purchase due calculation is invalid.");

                var dueAdjustedAmount = Math.Min(
                    totalReturnAmount,
                    currentDueAmount);

                var remainingSettlementAmount =
                    totalReturnAmount - dueAdjustedAmount;

                // =====================================
                // 16. Create Purchase Return
                // =====================================

                var purchaseReturn = new PurchaseReturn
                {
                    PurchaseId = purchase.Id,
                    ReturnDate = returnDate,
                    TotalReturnAmount = totalReturnAmount,
                    DueAdjustedAmount = dueAdjustedAmount,
                    SettlementType = request.SettlementType,
                    ReturnReason = request.ReturnReason.Trim(),
                    Notes = request.Notes?.Trim()
                };

                await _context.PurchaseReturns.AddAsync(purchaseReturn);

                await _context.SaveChangesAsync();

                // =====================================
                // 17. Create Return Details
                // =====================================

                foreach (var item in requestedItems)
                {
                    var detail = detailDictionary[item.PurchaseDetailId];

                    var returnDetail = new PurchaseReturnDetail
                    {
                        PurchaseReturnId = purchaseReturn.Id,
                        PurchaseDetailId = detail.Id,
                        ProductId = detail.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = detail.UnitPrice,
                        TotalPrice = item.Quantity * detail.UnitPrice,
                        Condition = item.Condition
                    };

                    await _context.PurchaseReturnDetails.AddAsync(
                        returnDetail);
                }

                // =====================================
                // 18. Reduce Product Stock
                // =====================================

                foreach (var item in requestedItems)
                {
                    var detail = detailDictionary[item.PurchaseDetailId];

                    var product = products[detail.ProductId];

                    var previousStock = product.StockQuantity;

                    product.StockQuantity -= item.Quantity;

                    var conditionText = item.Condition == 1
                        ? "Normal"
                        : "Damaged";

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = product.Id,
                        TransactionType =
                            InventoryTransactionType.StockOut,
                        QuantityChange = -item.Quantity,
                        PreviousStock = previousStock,
                        NewStock = product.StockQuantity,
                        Remarks =
                            $"Purchase Return ({conditionText}): {purchase.InvoiceNumber}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _context.InventoryTransactions.AddAsync(
                        inventoryTransaction);
                }

                // =====================================
                // 19. Record Remaining Refund / Advance
                // =====================================

                if (remainingSettlementAmount > 0)
                {
                    var supplierTransaction =
                        new SupplierCreditTransaction
                        {
                            SupplierId = purchase.SupplierId,
                            PurchaseId = purchase.Id,
                            Amount = remainingSettlementAmount,

                            // 4 = Supplier Refund Received
                            // 5 = Supplier Advance Created
                            TransactionType =
                                request.SettlementType == 1 ? 4 : 5,

                            TransactionDate = DateTime.UtcNow,

                            Description =
                                request.SettlementType == 1
                                ? $"Refund received for purchase return #{purchase.InvoiceNumber}"
                                : $"Supplier advance created from purchase return #{purchase.InvoiceNumber}"
                        };

                    await _context.SupplierCreditTransactions.AddAsync(
                        supplierTransaction);
                }

                // =====================================
                // 20. Save and Commit
                // =====================================

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await MapPurchaseReturnAsync(purchaseReturn);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================
        // Get Purchase Payment History
        // =====================================

        public async Task<IEnumerable<PurchasePaymentResponseDto>>
            GetPaymentsByPurchaseIdAsync(int purchaseId)
        {
            if (purchaseId <= 0)
                throw new ArgumentException(
                    "Invalid purchase ID.");

            // 1. Check Purchase Exists

            var purchaseExists = await _context.Purchases
                .AsNoTracking()
                .AnyAsync(p => p.Id == purchaseId);

            if (!purchaseExists)
                throw new ArgumentException(
                    "Purchase not found.");

            // 2. Get Payment History

            var payments = await _context.PurchasePayments
                .AsNoTracking()
                .Where(p => p.PurchaseId == purchaseId)
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.Id)
                .Select(p => new PurchasePaymentResponseDto
                {
                    Id = p.Id,
                    PurchaseId = p.PurchaseId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    PaymentDate = p.PaymentDate,
                    Notes = p.Notes
                })
                .ToListAsync();

            return payments;
        }

        // =====================================
        // Map Purchase Return To Response DTO
        // =====================================

        private async Task<PurchaseReturnResponseDto>
            MapPurchaseReturnAsync(PurchaseReturn purchaseReturn)
        {
            var purchaseInfo = await (
                from purchase in _context.Purchases.AsNoTracking()
                join supplier in _context.Suppliers.AsNoTracking()
                    on purchase.SupplierId equals supplier.Id
                where purchase.Id == purchaseReturn.PurchaseId
                select new
                {
                    purchase.InvoiceNumber,
                    purchase.SupplierId,
                    SupplierName = supplier.Name
                }
            ).FirstOrDefaultAsync();

            if (purchaseInfo == null)
                throw new Exception(
                    "Purchase information not found for return.");

            var items = await (
                from detail in _context.PurchaseReturnDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.PurchaseReturnId == purchaseReturn.Id
                select new PurchaseReturnItemResponseDto
                {
                    Id = detail.Id,
                    PurchaseDetailId = detail.PurchaseDetailId,
                    ProductId = detail.ProductId,
                    ProductName = product.Name,
                    ProductCode = product.ProductCode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice,
                    Condition = detail.Condition
                }
            ).ToListAsync();

            return new PurchaseReturnResponseDto
            {
                Id = purchaseReturn.Id,
                PurchaseId = purchaseReturn.PurchaseId,
                InvoiceNumber = purchaseInfo.InvoiceNumber,
                SupplierId = purchaseInfo.SupplierId,
                SupplierName = purchaseInfo.SupplierName,
                ReturnDate = purchaseReturn.ReturnDate,
                TotalReturnAmount = purchaseReturn.TotalReturnAmount,
                DueAdjustedAmount = purchaseReturn.DueAdjustedAmount,
                SettlementType = purchaseReturn.SettlementType,
                ReturnReason = purchaseReturn.ReturnReason,
                Notes = purchaseReturn.Notes,
                Items = items
            };
        }

        // =====================================
        // Map Purchase Entity To Response DTO
        // =====================================

        private async Task<PurchaseResponseDto> MapPurchaseAsync(
            Purchase purchase)
        {
            var supplierName = await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.Id == purchase.SupplierId)
                .Select(s => s.Name)
                .FirstOrDefaultAsync();

            var items = await (
                from detail in _context.PurchaseDetails.AsNoTracking()
                join product in _context.Products.AsNoTracking()
                    on detail.ProductId equals product.Id
                where detail.PurchaseId == purchase.Id
                select new PurchaseItemResponseDto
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

            // Calculate total due adjustment from purchase returns

            var returnDueAdjustedAmount = await _context.PurchaseReturns
                .AsNoTracking()
                .Where(r => r.PurchaseId == purchase.Id)
                .SumAsync(r => (decimal?)r.DueAdjustedAmount) ?? 0m;

            return new PurchaseResponseDto
            {
                Id = purchase.Id,
                InvoiceNumber = purchase.InvoiceNumber,
                SupplierId = purchase.SupplierId,
                SupplierName = supplierName ?? "Unknown Supplier",
                PurchaseDate = purchase.PurchaseDate,
                TotalAmount = purchase.TotalAmount,
                Discount = purchase.Discount,
                NetAmount = purchase.NetAmount,
                PaidAmount = purchase.PaidAmount,
                AdvanceAdjustedAmount = purchase.AdvanceAdjustedAmount,
                ReturnDueAdjustedAmount = returnDueAdjustedAmount,
                Notes = purchase.Notes,
                Status = purchase.Status,
                Items = items
            };
        }
    }
}
