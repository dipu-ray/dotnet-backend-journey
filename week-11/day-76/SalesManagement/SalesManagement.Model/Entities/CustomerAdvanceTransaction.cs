
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class CustomerAdvanceTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        // Transaction Type:
        // 1 = Opening Balance Credit
        // 2 = Advance Received
        // 3 = Sale Advance Adjustment (Debit)
        // 4 = Sale Return Credit
        // 5 = Sale Cancellation Advance Restore
        // 6 = Sale Cancellation Customer Credit
        // 7 = Manual Debit
        // 8 = Manual Credit
        [Range(1, 8)]
        public int TransactionType { get; set; }

        // Always store a positive amount.
        // Credit or Debit is determined by TransactionType.
        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        // Nullable because not every wallet transaction involves a new payment.
        public int? PaymentMethod { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Optional references to the originating business records.
        public int? SaleId { get; set; }

        public int? SaleReturnId { get; set; }

        public int? SaleCancellationId { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; } = null!;

        public Sale? Sale { get; set; }

        public SaleReturn? SaleReturn { get; set; }

        public SaleCancellation? SaleCancellation { get; set; }
    }
}
