using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal TotalAmount { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal Discount { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal NetAmount { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Sale Cancellation
        [StringLength(500)]
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        // Sale Status: 1 = Active, 2 = Cancelled,
        // 3 = Partially Returned, 4 = Fully Returned
        [Range(1, 4)]
        public int Status { get; set; } = 1;

        // Payment
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal PaidAmount { get; set; }
    }
}