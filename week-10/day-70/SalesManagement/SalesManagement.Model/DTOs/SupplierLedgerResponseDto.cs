
namespace SalesManagement.Model.DTOs
{
    public class SupplierLedgerResponseDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;

        // Opening Balance
        public decimal OpeningPayable { get; set; }
        public decimal OpeningAdvance { get; set; }

        // Transaction Summary
        public decimal TotalPurchaseDue { get; set; }
        public decimal TotalSupplierPayments { get; set; }
        public decimal TotalAdvanceCreated { get; set; }
        public decimal TotalAdvanceAdjusted { get; set; }
        public decimal TotalRefundReceived { get; set; }

        // Closing Balance
        public decimal ClosingPayable { get; set; }
        public decimal ClosingAdvance { get; set; }

        // Ledger Details
        public List<SupplierLedgerEntryDto> Transactions { get; set; } = new();
    }

    public class SupplierLedgerEntryDto
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Payable Movement
        public decimal PayableIncrease { get; set; }
        public decimal PayableDecrease { get; set; }
        public decimal PayableBalance { get; set; }

        // Advance Movement
        public decimal AdvanceIncrease { get; set; }
        public decimal AdvanceDecrease { get; set; }
        public decimal AdvanceBalance { get; set; }

        // Refund
        public decimal RefundReceived { get; set; }
    }
}
