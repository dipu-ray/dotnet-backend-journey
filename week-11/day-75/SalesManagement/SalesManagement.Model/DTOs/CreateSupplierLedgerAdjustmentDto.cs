
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreateSupplierLedgerAdjustmentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        // 1 = Debit, 2 = Credit
        [Required]
        [Range(1, 2)]
        public int TransactionType { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999999")]
        public decimal Amount { get; set; }

        public DateTimeOffset? TransactionDate { get; set; }

        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
