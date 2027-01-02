
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.DAL.Repositories;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public CustomerService(
            IUnitOfWork unitOfWork,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _unitOfWork.Customers.GetAllAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Customers.GetByIdAsync(id);
        }

        public async Task AddAsync(Customer customer)
        {
            customer.Name = customer.Name.Trim();
            customer.Phone = customer.Phone.Trim();
            customer.Email = customer.Email?.Trim();
            customer.Address = customer.Address?.Trim();

            await _unitOfWork.Customers.AddAsync(customer);

            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existingCustomer =
                await _unitOfWork.Customers.GetByIdAsync(customer.Id);

            if (existingCustomer == null)
                return;

            bool hasFinancialHistory =
                await _context.Sales
                    .AnyAsync(s => s.CustomerId == customer.Id)
                ||
                await _context.CustomerCreditTransactions
                    .AnyAsync(t => t.CustomerId == customer.Id)
                ||
                await _context.CustomerFinancialTransactions
                    .AnyAsync(t => t.CustomerId == customer.Id)
                ||
                await _context.CustomerAdvanceTransactions
                    .AnyAsync(t => t.CustomerId == customer.Id);

            if (hasFinancialHistory &&
                existingCustomer.OpeningBalance != customer.OpeningBalance)
            {
                throw new InvalidOperationException(
                    "Opening balance cannot be changed because this customer already has financial transactions."
                );
            }

            existingCustomer.Name = customer.Name.Trim();
            existingCustomer.Phone = customer.Phone.Trim();
            existingCustomer.Email = customer.Email?.Trim();
            existingCustomer.Address = customer.Address?.Trim();

            if (!hasFinancialHistory)
            {
                existingCustomer.OpeningBalance =
                    customer.OpeningBalance;
            }

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer =
                await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer != null)
            {
                _unitOfWork.Customers.Delete(customer);

                await _unitOfWork.SaveAsync();
            }
        }

        // =====================================
        // Customer Ledger
        // =====================================

        public async Task<CustomerLedgerResponseDto?> GetLedgerAsync(
            int customerId,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                throw new ArgumentException(
                    "From date cannot be greater than To date."
                );
            }

            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                return null;

            // =====================================
            // Load All Sales
            // Including Cancelled Sales
            // =====================================

            var sales = await _context.Sales
                .AsNoTracking()
                .Where(s => s.CustomerId == customerId)
                .ToListAsync();

            var saleIds = sales
                .Select(s => s.Id)
                .ToList();

            var salesById = sales.ToDictionary(s => s.Id);

            // =====================================
            // Load Sale Payments
            // =====================================

            var payments = await _context.SalePayments
                .AsNoTracking()
                .Where(p => saleIds.Contains(p.SaleId))
                .ToListAsync();

            // =====================================
            // Load Sale Returns
            // =====================================

            var returns = await _context.SaleReturns
                .AsNoTracking()
                .Where(r => saleIds.Contains(r.SaleId))
                .ToListAsync();

            // =====================================
            // Load Sale Cancellations
            // =====================================

            var cancellations = await _context.SaleCancellations
                .AsNoTracking()
                .Where(c => c.CustomerId == customerId)
                .ToListAsync();

            // =====================================
            // Load Customer Financial Transactions
            // =====================================

            var financialTransactions =
                await _context.CustomerFinancialTransactions
                    .AsNoTracking()
                    .Where(t => t.CustomerId == customerId)
                    .ToListAsync();

            // =====================================
            // Create Ledger Events
            // =====================================

            var events = new List<LedgerEvent>();

            // =====================================
            // Sale Events
            // =====================================

            foreach (var sale in sales)
            {
                events.Add(new LedgerEvent(
                    sale.SaleDate,
                    "Sale",
                    sale.InvoiceNumber,
                    $"Sale Invoice: {sale.InvoiceNumber}",
                    sale.NetAmount,
                    0,
                    1,
                    sale.Id
                ));
            }

            // =====================================
            // Payment Events
            // =====================================

            foreach (var payment in payments)
            {
                if (!salesById.TryGetValue(
                    payment.SaleId, out var sale))
                {
                    continue;
                }

                events.Add(new LedgerEvent(
                    payment.PaymentDate,
                    "Payment",
                    sale.InvoiceNumber,
                    $"Payment received for Invoice: {sale.InvoiceNumber}",
                    0,
                    payment.Amount,
                    2,
                    payment.Id
                ));
            }

            // =====================================
            // Sale Return Events
            // =====================================

            foreach (var saleReturn in returns)
            {
                if (!salesById.TryGetValue(
                    saleReturn.SaleId, out var sale))
                {
                    continue;
                }

                // Full return amount reduces customer balance.
                // CustomerCreditTransaction is an internal allocation
                // and must not be counted again.

                events.Add(new LedgerEvent(
                    saleReturn.ReturnDate,
                    "Sale Return",
                    sale.InvoiceNumber,
                    $"Sale Return: {sale.InvoiceNumber}",
                    0,
                    saleReturn.TotalReturnAmount,
                    3,
                    saleReturn.Id
                ));
            }

            // =====================================
            // Cancellation Events
            // =====================================

            foreach (var cancellation in cancellations)
            {
                if (!salesById.TryGetValue(
                    cancellation.SaleId, out var sale))
                {
                    continue;
                }

                // Reverse the complete original Sale.
                // This removes the customer's entire invoice liability.

                events.Add(new LedgerEvent(
                    cancellation.CancelledAt,
                    "Cancellation Reversal",
                    sale.InvoiceNumber,
                    $"Sale cancellation reversal: {sale.InvoiceNumber}",
                    0,
                    sale.NetAmount,
                    4,
                    cancellation.Id
                ));

                // Cancellation Fee is retained by the business.
                // It is NOT a cash receipt.
                // Debit offsets the retained portion of the reversal.

                if (cancellation.CancellationFee > 0)
                {
                    events.Add(new LedgerEvent(
                        cancellation.CancelledAt,
                        "Cancellation Fee",
                        sale.InvoiceNumber,
                        $"Cancellation fee for Invoice: {sale.InvoiceNumber}",
                        cancellation.CancellationFee,
                        0,
                        6,
                        cancellation.Id
                    ));
                }
            }

            // =====================================
            // Financial Transaction Events
            // =====================================

            foreach (var transaction in financialTransactions)
            {
                decimal debit = 0;
                decimal credit = 0;

                string transactionType;
                string description;
                int priority;

                switch (transaction.TransactionType)
                {
                    case 1:
                        // Advance Received
                        transactionType = "Advance Received";
                        description = transaction.Description;
                        credit = transaction.Amount;
                        priority = 2;
                        break;

                    case 2:
                        // Refund Paid
                        transactionType = "Refund Paid";
                        description = transaction.Description;
                        debit = transaction.Amount;
                        priority = 5;
                        break;

                    case 3:
                        // Manual Debit
                        transactionType = "Manual Debit";
                        description = transaction.Description;
                        debit = transaction.Amount;
                        priority = 7;
                        break;

                    case 4:
                        // Manual Credit
                        transactionType = "Manual Credit";
                        description = transaction.Description;
                        credit = transaction.Amount;
                        priority = 7;
                        break;

                    default:
                        continue;
                }

                events.Add(new LedgerEvent(
                    transaction.TransactionDate,
                    transactionType,
                    transaction.ReferenceNumber ?? string.Empty,
                    description,
                    debit,
                    credit,
                    priority,
                    transaction.Id
                ));
            }

            // =====================================
            // Sort All Events
            // =====================================

            var orderedEvents = events
                .OrderBy(e => e.TransactionDate)
                .ThenBy(e => e.Priority)
                .ThenBy(e => e.Id)
                .ToList();

            // =====================================
            // Opening Balance
            // =====================================

            decimal openingBalance = customer.OpeningBalance;

            // =====================================
            // Apply Transactions Before FromDate
            // =====================================

            if (fromDate.HasValue)
            {
                var previousEvents = orderedEvents
                    .Where(e =>
                        e.TransactionDate.Date <
                        fromDate.Value.Date);

                foreach (var item in previousEvents)
                {
                    openingBalance += item.Debit - item.Credit;
                }
            }

            decimal periodOpeningBalance = openingBalance;

            // =====================================
            // Apply Date Filter
            // =====================================

            var periodEvents = orderedEvents
                .Where(e =>
                    (!fromDate.HasValue ||
                     e.TransactionDate.Date >= fromDate.Value.Date)
                    &&
                    (!toDate.HasValue ||
                     e.TransactionDate.Date <= toDate.Value.Date))
                .ToList();

            // =====================================
            // Initialize Response
            // =====================================

            var response = new CustomerLedgerResponseDto
            {
                CustomerId = customer.Id,
                CustomerName = customer.Name,

                OpeningDue = Math.Max(0, periodOpeningBalance),
                OpeningAdvance = Math.Max(0, -periodOpeningBalance)
            };

            decimal runningBalance = periodOpeningBalance;

            // =====================================
            // Generate Ledger Entries
            // =====================================

            foreach (var item in periodEvents)
            {
                runningBalance += item.Debit - item.Credit;

                response.Transactions.Add(
                    new CustomerLedgerEntryDto
                    {
                        TransactionDate = item.TransactionDate,
                        TransactionType = item.TransactionType,
                        ReferenceNumber = item.ReferenceNumber,
                        Description = item.Description,
                        Debit = item.Debit,
                        Credit = item.Credit,
                        Balance = runningBalance
                    }
                );

                switch (item.TransactionType)
                {
                    case "Sale":
                        response.TotalSales += item.Debit;
                        break;

                    case "Payment":
                        response.TotalPayments += item.Credit;
                        break;

                    case "Sale Return":
                        response.TotalReturns += item.Credit;
                        break;

                    case "Refund Paid":
                        response.TotalRefunds += item.Debit;
                        break;

                    case "Advance Received":
                        response.TotalAdvanceReceived += item.Credit;
                        break;

                    case "Manual Debit":
                        response.TotalManualDebit += item.Debit;
                        break;

                    case "Manual Credit":
                        response.TotalManualCredit += item.Credit;
                        break;

                    case "Cancellation Reversal":
                        response.TotalCancelledSales += item.Credit;
                        break;

                    case "Cancellation Fee":
                        response.TotalCancellationFees += item.Debit;
                        break;
                }
            }

            // =====================================
            // Closing Balance
            // =====================================

            response.ClosingDue = Math.Max(0, runningBalance);
            response.ClosingAdvance = Math.Max(0, -runningBalance);

            return response;
        }

        // =====================================
        // Internal Ledger Event
        // =====================================

        private sealed record LedgerEvent(
            DateTime TransactionDate,
            string TransactionType,
            string ReferenceNumber,
            string Description,
            decimal Debit,
            decimal Credit,
            int Priority,
            int Id
        );
    }
}
