
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.BLL.Services
{
    public class CustomerAdvanceService : ICustomerAdvanceService
    {
        private readonly ApplicationDbContext _context;

        public CustomerAdvanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // Get Available Wallet Balance
        // =====================================

        public async Task<decimal> GetAvailableBalanceAsync(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            bool customerExists = await _context.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                throw new KeyNotFoundException(
                    "Customer not found.");

            var transactions = await _context.CustomerAdvanceTransactions
                .AsNoTracking()
                .Where(t => t.CustomerId == customerId)
                .Select(t => new
                {
                    t.TransactionType,
                    t.Amount
                })
                .ToListAsync();

            decimal balance = 0;

            foreach (var transaction in transactions)
            {
                balance += GetSignedAmount(
                    transaction.TransactionType,
                    transaction.Amount);
            }

            if (balance < 0)
            {
                throw new InvalidOperationException(
                    "Customer wallet balance is negative. " +
                    "Wallet transactions require reconciliation.");
            }

            return balance;
        }

        // =====================================
        // Get Wallet Details and History
        // =====================================

        public async Task<CustomerAdvanceWalletResponseDto?> GetWalletAsync(
            int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                return null;

            var transactions = await _context.CustomerAdvanceTransactions
                .AsNoTracking()
                .Where(t => t.CustomerId == customerId)
                .OrderBy(t => t.TransactionDate)
                .ThenBy(t => t.Id)
                .ToListAsync();

            var response = new CustomerAdvanceWalletResponseDto
            {
                CustomerId = customer.Id,
                CustomerName = customer.Name
            };

            decimal runningBalance = 0;

            foreach (var transaction in transactions)
            {
                decimal credit = 0;
                decimal debit = 0;

                switch (transaction.TransactionType)
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                    case 6:
                    case 8:
                        credit = transaction.Amount;
                        break;

                    case 3:
                    case 7:
                        debit = transaction.Amount;
                        break;

                    default:
                        throw new InvalidOperationException(
                            $"Invalid wallet transaction type: " +
                            $"{transaction.TransactionType}");
                }

                runningBalance += credit - debit;

                response.Transactions.Add(
                    new CustomerAdvanceWalletEntryDto
                    {
                        Id = transaction.Id,
                        TransactionDate = transaction.TransactionDate,
                        TransactionType = transaction.TransactionType,
                        TransactionTypeName =
                            GetTransactionTypeName(
                                transaction.TransactionType),
                        ReferenceNumber =
                            transaction.ReferenceNumber ?? string.Empty,
                        Description = transaction.Description,
                        Credit = credit,
                        Debit = debit,
                        Balance = runningBalance
                    });

                switch (transaction.TransactionType)
                {
                    case 1:
                        response.TotalOpeningBalanceCredit += credit;
                        break;

                    case 2:
                        response.TotalAdvanceReceived += credit;
                        break;

                    case 3:
                        response.TotalAdvanceAdjusted += debit;
                        break;

                    case 4:
                        response.TotalReturnCredit += credit;
                        break;

                    case 5:
                        response.TotalCancellationRestore += credit;
                        break;

                    case 6:
                        response.TotalCancellationCredit += credit;
                        break;

                    case 7:
                        response.TotalManualDebit += debit;
                        break;

                    case 8:
                        response.TotalManualCredit += credit;
                        break;
                }
            }

            if (runningBalance < 0)
            {
                throw new InvalidOperationException(
                    "Customer wallet balance is negative. " +
                    "Wallet transactions require reconciliation.");
            }

            response.AvailableBalance = runningBalance;

            return response;
        }

        // =====================================
        // Wallet Transaction Sign
        // =====================================

        private static decimal GetSignedAmount(
            int transactionType,
            decimal amount)
        {
            return transactionType switch
            {
                1 or 2 or 4 or 5 or 6 or 8 => amount,
                3 or 7 => -amount,

                _ => throw new InvalidOperationException(
                    $"Invalid wallet transaction type: {transactionType}")
            };
        }

        // =====================================
        // Transaction Type Name
        // =====================================

        private static string GetTransactionTypeName(int transactionType)
        {
            return transactionType switch
            {
                1 => "Opening Balance Credit",
                2 => "Advance Received",
                3 => "Sale Advance Adjustment",
                4 => "Sale Return Credit",
                5 => "Sale Cancellation Advance Restore",
                6 => "Sale Cancellation Customer Credit",
                7 => "Manual Debit",
                8 => "Manual Credit",

                _ => "Unknown Transaction"
            };
        }
    }
}
