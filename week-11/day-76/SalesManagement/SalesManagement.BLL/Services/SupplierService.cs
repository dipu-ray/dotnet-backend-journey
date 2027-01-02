
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public SupplierService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // =====================================
        // Get All Suppliers
        // =====================================

        public async Task<IEnumerable<SupplierResponseDto>> GetAllAsync()
        {
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();

            return suppliers.Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                Email = s.Email,
                Address = s.Address,
                OpeningBalance = s.OpeningBalance
            });
        }

        // =====================================
        // Get Supplier By ID
        // =====================================

        public async Task<SupplierResponseDto?> GetByIdAsync(int id)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);

            if (supplier == null)
                return null;

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address,
                OpeningBalance = supplier.OpeningBalance
            };
        }

        // =====================================
        // Create Supplier
        // =====================================

        public async Task<SupplierResponseDto> CreateAsync(
            CreateSupplierRequestDto request)
        {
            var supplier = new Supplier
            {
                Name = request.Name.Trim(),
                Phone = request.Phone.Trim(),
                Email = request.Email?.Trim(),
                Address = request.Address?.Trim(),
                OpeningBalance = request.OpeningBalance
            };

            await _unitOfWork.Suppliers.AddAsync(supplier);
            await _unitOfWork.SaveAsync();

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address,
                OpeningBalance = supplier.OpeningBalance
            };
        }

        // =====================================
        // Update Supplier
        // =====================================

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplierRequestDto request)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid supplier ID.");

            if (request == null)
                throw new ArgumentException(
                    "Supplier update request is required.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 1. Lock Supplier Row
                var existingSupplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {id}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (existingSupplier == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // 2. Check Financial History
                bool hasFinancialHistory =
                    await _context.Purchases
                        .AnyAsync(p => p.SupplierId == id)
                    ||
                    await _context.SupplierLedgerAdjustments
                        .AnyAsync(a => a.SupplierId == id)
                    ||
                    await _context.SupplierCreditTransactions
                        .AnyAsync(t => t.SupplierId == id);

                // 3. Prevent Opening Balance Changes
                if (hasFinancialHistory &&
                    request.OpeningBalance != existingSupplier.OpeningBalance)
                {
                    throw new InvalidOperationException(
                        "Opening balance cannot be changed because this supplier already has financial transactions.");
                }

                // 4. Update Supplier Information
                existingSupplier.Name = request.Name.Trim();
                existingSupplier.Phone = request.Phone.Trim();
                existingSupplier.Email = request.Email?.Trim();
                existingSupplier.Address = request.Address?.Trim();

                if (!hasFinancialHistory)
                {
                    existingSupplier.OpeningBalance = request.OpeningBalance;
                }

                // 5. Save and Commit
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
        // Delete Supplier
        // =====================================

        public async Task<bool> DeleteAsync(int id)
        {
            var supplier =
                await _unitOfWork.Suppliers.GetByIdAsync(id);

            if (supplier == null)
                return false;

            _unitOfWork.Suppliers.Delete(supplier);

            await _unitOfWork.SaveAsync();

            return true;
        }

        // =====================================
        // Create Manual Debit / Credit Adjustment
        // =====================================

        public async Task<bool> CreateLedgerAdjustmentAsync(
            CreateSupplierLedgerAdjustmentDto request)
        {
            if (request.SupplierId <= 0)
                throw new ArgumentException("Invalid supplier ID.");

            if (request.TransactionType != 1 &&
                request.TransactionType != 2)
            {
                throw new ArgumentException(
                    "Invalid transaction type. Use 1 for Debit or 2 for Credit.");
            }

            if (request.Amount <= 0)
                throw new ArgumentException(
                    "Adjustment amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(request.Description))
                throw new ArgumentException(
                    "Description is required.");

            // =====================================
            // Validate Transaction Date
            // Past and current dates are allowed.
            // Future dates are not allowed.
            // =====================================

            var nowUtc = DateTimeOffset.UtcNow;

            var transactionDate =
                request.TransactionDate?.ToUniversalTime()
                ?? nowUtc;

            if (transactionDate > nowUtc)
            {
                throw new ArgumentException(
                    "Transaction date cannot be in the future.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                // 1. Lock Supplier Row
                var supplier = await _context.Suppliers
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM [Suppliers] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [Id] = {request.SupplierId}")
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (supplier == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // 2. Create Ledger Adjustment
                var adjustment = new SupplierLedgerAdjustment
                {
                    SupplierId = supplier.Id,
                    TransactionType = request.TransactionType,
                    Amount = request.Amount,
                    TransactionDate = transactionDate.UtcDateTime,
                    ReferenceNumber = request.ReferenceNumber?.Trim(),
                    Description = request.Description.Trim()
                };

                await _context.SupplierLedgerAdjustments.AddAsync(adjustment);

                // 3. Save and Commit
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
        // Get Supplier Ledger
        // Bangladesh Business Time (UTC+6)
        // =====================================

        public async Task<SupplierLedgerResponseDto?> GetLedgerAsync(
            int supplierId,
            DateOnly? fromDate = null,
            DateOnly? toDate = null)
        {
            if (supplierId <= 0)
                throw new ArgumentException("Invalid supplier ID.");

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                throw new ArgumentException(
                    "From date cannot be greater than To date.");
            }

            var supplier = await _context.Suppliers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == supplierId);

            if (supplier == null)
                return null;

            // Bangladesh Business Time (UTC+6)
            var bangladeshTimeOffset = TimeSpan.FromHours(6);

            DateTime startDateUtc = fromDate.HasValue
                ? new DateTimeOffset(
                    fromDate.Value.ToDateTime(TimeOnly.MinValue),
                    bangladeshTimeOffset).UtcDateTime
                : DateTime.MinValue;

            DateTime endDateExclusiveUtc = toDate.HasValue
                ? new DateTimeOffset(
                    toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue),
                    bangladeshTimeOffset).UtcDateTime
                : DateTime.MaxValue;

            // =====================================
            // Load Purchases
            // =====================================

            var purchases = await _context.Purchases
                .AsNoTracking()
                .Where(p => p.SupplierId == supplierId)
                .ToListAsync();

            var purchaseIds = purchases
                .Select(p => p.Id)
                .ToList();

            // =====================================
            // Load Purchase Payments
            // =====================================

            var payments = await _context.PurchasePayments
                .AsNoTracking()
                .Where(p => purchaseIds.Contains(p.PurchaseId))
                .ToListAsync();

            // =====================================
            // Load Purchase Returns
            // =====================================

            var purchaseReturns = await _context.PurchaseReturns
                .AsNoTracking()
                .Where(r => purchaseIds.Contains(r.PurchaseId))
                .ToListAsync();

            // =====================================
            // Load Manual Adjustments
            // =====================================

            var adjustments = await _context.SupplierLedgerAdjustments
                .AsNoTracking()
                .Where(a => a.SupplierId == supplierId)
                .ToListAsync();

            // =====================================
            // Prepare Ledger Events
            // =====================================

            var events = new List<LedgerEvent>();

            foreach (var purchase in purchases)
            {
                // Purchase Payable
                events.Add(new LedgerEvent
                {
                    TransactionDate = purchase.PurchaseDate,
                    Priority = 1,
                    SourceId = purchase.Id,
                    TransactionType = "Purchase",
                    ReferenceNumber = purchase.InvoiceNumber,
                    Description = "Purchase created",
                    PayableIncrease = purchase.NetAmount
                });

                // Supplier Advance Adjustment
                if (purchase.AdvanceAdjustedAmount > 0)
                {
                    events.Add(new LedgerEvent
                    {
                        TransactionDate = purchase.PurchaseDate,
                        Priority = 2,
                        SourceId = purchase.Id,
                        TransactionType = "Purchase Advance Adjusted",
                        ReferenceNumber = purchase.InvoiceNumber,
                        Description =
                            "Existing supplier advance adjusted against purchase",
                        PayableDecrease =
                            purchase.AdvanceAdjustedAmount,
                        AdvanceDecrease =
                            purchase.AdvanceAdjustedAmount
                    });
                }

                var purchasePayments = payments
                    .Where(p => p.PurchaseId == purchase.Id)
                    .ToList();

                // Supplier Payments
                foreach (var payment in purchasePayments)
                {
                    events.Add(new LedgerEvent
                    {
                        TransactionDate = payment.PaymentDate,
                        Priority = 3,
                        SourceId = payment.Id,
                        TransactionType = "Supplier Payment",
                        ReferenceNumber = purchase.InvoiceNumber,
                        Description = payment.Notes
                            ?? "Payment made for purchase",
                        PayableDecrease = payment.Amount
                    });
                }

                // Cancelled Purchase
                if (purchase.Status == 2)
                {
                    decimal totalPaid =
                        purchasePayments.Sum(p => p.Amount);

                    decimal remainingDue = Math.Max(
                        0,
                        purchase.NetAmount
                        - totalPaid
                        - purchase.AdvanceAdjustedAmount);

                    DateTime cancellationDate =
                        purchase.CancelledAt ?? purchase.PurchaseDate;

                    // Reverse Remaining Payable
                    if (remainingDue > 0)
                    {
                        events.Add(new LedgerEvent
                        {
                            TransactionDate = cancellationDate,
                            Priority = 4,
                            SourceId = purchase.Id,
                            TransactionType = "Purchase Cancellation",
                            ReferenceNumber = purchase.InvoiceNumber,
                            Description = purchase.CancellationReason
                                ?? "Purchase cancelled",
                            PayableDecrease = remainingDue
                        });
                    }

                    // Restore Previously Adjusted Advance
                    if (purchase.AdvanceAdjustedAmount > 0)
                    {
                        events.Add(new LedgerEvent
                        {
                            TransactionDate = cancellationDate,
                            Priority = 5,
                            SourceId = purchase.Id,
                            TransactionType = "Purchase Advance Restored",
                            ReferenceNumber = purchase.InvoiceNumber,
                            Description =
                                "Previously adjusted supplier advance restored after purchase cancellation",
                            AdvanceIncrease =
                                purchase.AdvanceAdjustedAmount
                        });
                    }

                    // Settlement Type 1 = Refund Received
                    if (purchase.SettlementType == 1 &&
                        totalPaid > 0)
                    {
                        events.Add(new LedgerEvent
                        {
                            TransactionDate = cancellationDate,
                            Priority = 6,
                            SourceId = purchase.Id,
                            TransactionType = "Supplier Refund",
                            ReferenceNumber = purchase.InvoiceNumber,
                            Description =
                                "Payment refunded by supplier",
                            RefundReceived = totalPaid
                        });
                    }

                    // Settlement Type 2 = Supplier Advance
                    if (purchase.SettlementType == 2 &&
                        totalPaid > 0)
                    {
                        events.Add(new LedgerEvent
                        {
                            TransactionDate = cancellationDate,
                            Priority = 6,
                            SourceId = purchase.Id,
                            TransactionType = "Supplier Advance",
                            ReferenceNumber = purchase.InvoiceNumber,
                            Description =
                                "Advance created from cancelled purchase",
                            AdvanceIncrease = totalPaid
                        });
                    }
                }
            }

            // =====================================
            // Purchase Return Ledger Events
            // =====================================

            foreach (var purchaseReturn in purchaseReturns)
            {
                var purchase = purchases.FirstOrDefault(
                    p => p.Id == purchaseReturn.PurchaseId);

                if (purchase == null)
                    continue;

                decimal dueAdjustedAmount =
                    purchaseReturn.DueAdjustedAmount;

                decimal remainingAmount = Math.Max(
                    0,
                    purchaseReturn.TotalReturnAmount
                    - dueAdjustedAmount);

                var ledgerEvent = new LedgerEvent
                {
                    TransactionDate = purchaseReturn.ReturnDate,
                    Priority = 7,
                    SourceId = purchaseReturn.Id,
                    TransactionType = "Purchase Return",
                    ReferenceNumber =
                        $"{purchase.InvoiceNumber} / Return #{purchaseReturn.Id}",
                    Description = purchaseReturn.ReturnReason,
                    PayableDecrease = dueAdjustedAmount
                };

                // SettlementType 1 = Refund Received
                if (purchaseReturn.SettlementType == 1)
                {
                    ledgerEvent.RefundReceived = remainingAmount;
                }
                // SettlementType 2 = Supplier Credit / Advance
                else if (purchaseReturn.SettlementType == 2)
                {
                    ledgerEvent.AdvanceIncrease = remainingAmount;
                }

                events.Add(ledgerEvent);
            }

            // =====================================
            // Manual Debit / Credit Adjustments
            // =====================================

            foreach (var adjustment in adjustments)
            {
                var ledgerEvent = new LedgerEvent
                {
                    TransactionDate = adjustment.TransactionDate,
                    Priority = 8,
                    SourceId = adjustment.Id,
                    TransactionType =
                        adjustment.TransactionType == 1
                            ? "Manual Debit"
                            : "Manual Credit",
                    ReferenceNumber =
                        adjustment.ReferenceNumber ?? string.Empty,
                    Description = adjustment.Description
                };

                if (adjustment.TransactionType == 1)
                {
                    // Manual Debit increases supplier payable.
                    ledgerEvent.PayableIncrease = adjustment.Amount;
                }
                else if (adjustment.TransactionType == 2)
                {
                    // Manual Credit is applied dynamically:
                    // 1. Reduce payable.
                    // 2. Convert excess amount into supplier advance.
                    ledgerEvent.ManualCreditAmount = adjustment.Amount;
                }

                events.Add(ledgerEvent);
            }

            // =====================================
            // Sort All Events
            // =====================================

            var orderedEvents = events
                .Where(e => e.TransactionDate < endDateExclusiveUtc)
                .OrderBy(e => e.TransactionDate)
                .ThenBy(e => e.Priority)
                .ThenBy(e => e.SourceId)
                .ToList();

            // =====================================
            // Calculate Period Opening Balance
            // =====================================

            decimal payableBalance =
                supplier.OpeningBalance > 0
                    ? supplier.OpeningBalance
                    : 0;

            decimal advanceBalance =
                supplier.OpeningBalance < 0
                    ? Math.Abs(supplier.OpeningBalance)
                    : 0;

            foreach (var item in orderedEvents)
            {
                if (item.TransactionDate >= startDateUtc)
                    break;

                ApplyLedgerEvent(
                    item,
                    ref payableBalance,
                    ref advanceBalance);
            }

            decimal periodOpeningPayable = payableBalance;
            decimal periodOpeningAdvance = advanceBalance;

            // =====================================
            // Calculate Period Ledger
            // =====================================

            decimal totalPurchaseDue = 0;
            decimal totalSupplierPayments = 0;
            decimal totalAdvanceCreated = 0;
            decimal totalAdvanceAdjusted = 0;
            decimal totalRefundReceived = 0;

            var ledgerEntries = new List<SupplierLedgerEntryDto>();

            foreach (var item in orderedEvents)
            {
                if (item.TransactionDate < startDateUtc)
                    continue;

                ApplyLedgerEvent(
                    item,
                    ref payableBalance,
                    ref advanceBalance);

                if (item.TransactionType == "Purchase")
                    totalPurchaseDue += item.PayableIncrease;

                if (item.TransactionType == "Supplier Payment")
                    totalSupplierPayments += item.PayableDecrease;

                // Count newly created advances.
                // Restored advance is not a newly created advance.
                if (item.TransactionType != "Purchase Advance Restored")
                {
                    totalAdvanceCreated += item.AdvanceIncrease;
                }

                totalAdvanceAdjusted += item.AdvanceDecrease;

                totalRefundReceived += item.RefundReceived;

                ledgerEntries.Add(new SupplierLedgerEntryDto
                {
                    TransactionDate = item.TransactionDate,
                    TransactionType = item.TransactionType,
                    ReferenceNumber = item.ReferenceNumber,
                    Description = item.Description,

                    PayableIncrease = item.PayableIncrease,
                    PayableDecrease = item.PayableDecrease,
                    PayableBalance = payableBalance,

                    AdvanceIncrease = item.AdvanceIncrease,
                    AdvanceDecrease = item.AdvanceDecrease,
                    AdvanceBalance = advanceBalance,

                    RefundReceived = item.RefundReceived
                });
            }

            return new SupplierLedgerResponseDto
            {
                SupplierId = supplier.Id,
                SupplierName = supplier.Name,

                OpeningPayable = periodOpeningPayable,
                OpeningAdvance = periodOpeningAdvance,

                TotalPurchaseDue = totalPurchaseDue,
                TotalSupplierPayments = totalSupplierPayments,
                TotalAdvanceCreated = totalAdvanceCreated,
                TotalAdvanceAdjusted = totalAdvanceAdjusted,
                TotalRefundReceived = totalRefundReceived,

                ClosingPayable = payableBalance,
                ClosingAdvance = advanceBalance,

                Transactions = ledgerEntries
            };
        }

        // =====================================
        // Apply Ledger Event
        // =====================================

        private static void ApplyLedgerEvent(
            LedgerEvent item,
            ref decimal payableBalance,
            ref decimal advanceBalance)
        {
            // Apply normal payable changes
            payableBalance += item.PayableIncrease;
            payableBalance -= item.PayableDecrease;

            // Apply normal advance changes
            advanceBalance += item.AdvanceIncrease;
            advanceBalance -= item.AdvanceDecrease;

            // Manual Credit:
            // First reduce payable, then create advance.
            if (item.ManualCreditAmount > 0)
            {
                decimal appliedToPayable = Math.Min(
                    item.ManualCreditAmount,
                    Math.Max(0m, payableBalance));

                decimal excessAdvance =
                    item.ManualCreditAmount - appliedToPayable;

                payableBalance -= appliedToPayable;
                advanceBalance += excessAdvance;

                // Store actual applied amounts for ledger response.
                item.PayableDecrease += appliedToPayable;
                item.AdvanceIncrease += excessAdvance;
            }
        }

        // =====================================
        // Internal Ledger Event
        // =====================================

        private class LedgerEvent
        {
            public DateTime TransactionDate { get; set; }

            public int Priority { get; set; }

            // Stable source entity ID for deterministic sorting
            public int SourceId { get; set; }

            public string TransactionType { get; set; } = string.Empty;

            public string ReferenceNumber { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public decimal PayableIncrease { get; set; }

            public decimal PayableDecrease { get; set; }

            public decimal AdvanceIncrease { get; set; }

            public decimal AdvanceDecrease { get; set; }

            public decimal RefundReceived { get; set; }

            // Original manual credit amount.
            // Applied dynamically during chronological ledger calculation.
            public decimal ManualCreditAmount { get; set; }
        }
    }
}
