
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class Purchase
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal TotalAmount { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal Discount { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal NetAmount { get; set; }

        // Actual payment made to supplier
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal PaidAmount { get; set; }

        // Amount adjusted from existing supplier advance
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal AdvanceAdjustedAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        // 1 = Active, 2 = Cancelled
        [Range(1, 2)]
        public int Status { get; set; } = 1;

        [StringLength(500)]
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        // 1 = Refund from Supplier
        // 2 = Keep as Supplier Advance
        [Range(1, 2)]
        public int? SettlementType { get; set; }

        // Navigation Properties
        public Supplier? Supplier { get; set; }

        public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
            = new List<PurchaseDetail>();
    }
}
