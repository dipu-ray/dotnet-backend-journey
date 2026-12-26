
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CancelPurchaseRequestDto
    {
        [Required]
        [StringLength(500, MinimumLength = 3)]
        public string Reason { get; set; } = string.Empty;

        // 1 = Refund from Supplier
        // 2 = Keep as Supplier Advance
        [Range(1, 2)]
        public int SettlementType { get; set; }
    }
}
