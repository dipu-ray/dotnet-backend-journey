
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreateSaleRequest
    {
        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal Discount { get; set; }

        // Amount to adjust from Customer Advance Wallet
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal AdvanceAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateSaleDetailRequest> Items { get; set; } = new();
    }

    public class CreateSaleDetailRequest
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Quantity { get; set; }

        // Backend uses Product.SellingPrice.
        // This property is retained for existing API compatibility.
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal UnitPrice { get; set; }
    }
}
