
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class PurchaseReturn
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int PurchaseId { get; set; }

        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal TotalReturnAmount { get; set; }

        // Amount adjusted against supplier's outstanding due
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal DueAdjustedAmount { get; set; } = 0;

        // 1 = Refund
        // 2 = Supplier Credit / Advance
        [Range(1, 2)]
        public int SettlementType { get; set; }

        [Required]
        [StringLength(500)]
        public string ReturnReason { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
