
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreatePurchaseReturnRequestDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int PurchaseId { get; set; }

        public DateTimeOffset? ReturnDate { get; set; }

        // 1 = Refund
        // 2 = Supplier Credit / Advance
        [Required]
        [Range(1, 2)]
        public int SettlementType { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(500)]
        public string ReturnReason { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreatePurchaseReturnItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseReturnItemDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int PurchaseDetailId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999999")]
        public decimal Quantity { get; set; }

        // 1 = Normal
        // 2 = Damaged
        [Required]
        [Range(1, 2)]
        public int Condition { get; set; }
    }
}
