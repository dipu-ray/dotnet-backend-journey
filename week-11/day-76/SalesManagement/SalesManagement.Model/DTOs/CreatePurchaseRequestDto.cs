
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreatePurchaseRequestDto
    {
        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        // Purchase date with timezone offset.
        // Example: 2026-12-29T15:00:00+06:00
        public DateTimeOffset PurchaseDate { get; set; } = DateTimeOffset.Now;

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal Discount { get; set; } = 0;

        // Actual payment made to supplier
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal PaidAmount { get; set; } = 0;

        // Existing supplier advance adjusted against this purchase
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal AdvanceAdjustedAmount { get; set; } = 0;

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        [Range(1, 4)]
        public int PaymentMethod { get; set; } = 1;

        [StringLength(500)]
        public string? PaymentNotes { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreatePurchaseItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal UnitPrice { get; set; }
    }
}
