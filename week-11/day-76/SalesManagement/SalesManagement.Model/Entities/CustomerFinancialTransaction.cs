
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class CustomerFinancialTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        // 1 = Advance Received
        // 2 = Refund Paid
        // 3 = Manual Debit
        // 4 = Manual Credit
        [Range(1, 4)]
        public int TransactionType { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        [Range(1, 4)]
        public int? PaymentMethod { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
