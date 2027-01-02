
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SupplierLedgerAdjustment
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        // 1 = Debit (Payable Increase)
        // 2 = Credit (Payable Decrease)
        [Range(1, 2)]
        public int TransactionType { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
