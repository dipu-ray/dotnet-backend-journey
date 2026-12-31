
namespace SalesManagement.Model.DTOs
{
    public class CustomerLedgerResponseDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        // Opening Balance
        public decimal OpeningDue { get; set; }
        public decimal OpeningAdvance { get; set; }

        // Transaction Summary
        public decimal TotalSales { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal TotalAdvanceReceived { get; set; }
        public decimal TotalManualDebit { get; set; }
        public decimal TotalManualCredit { get; set; }

        // Cancellation Summary
        public decimal TotalCancelledSales { get; set; }
        public decimal TotalCancellationFees { get; set; }

        // Closing Balance
        public decimal ClosingDue { get; set; }
        public decimal ClosingAdvance { get; set; }

        // Ledger Details
        public List<CustomerLedgerEntryDto> Transactions { get; set; } = new();
    }

    public class CustomerLedgerEntryDto
    {
        public DateTime TransactionDate { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public string ReferenceNumber { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Debit increases customer due
        public decimal Debit { get; set; }

        // Credit decreases customer due
        public decimal Credit { get; set; }

        // Positive = Customer Due
        // Negative = Customer Advance
        public decimal Balance { get; set; }
    }
}
