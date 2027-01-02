
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class InventoryMovement
    {
        public int Id { get; set; }

        [EnumDataType(typeof(InventoryMovementType))]
        public InventoryMovementType MovementType { get; set; }

        public DateTime MovementDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(200)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Related inventory transactions
        public ICollection<InventoryTransaction> Transactions { get; set; }
            = new List<InventoryTransaction>();
    }

    public enum InventoryMovementType
    {
        StockTransfer = 1,
        DamagedDisposal = 2,
        StockAdjustment = 3
    }
}
