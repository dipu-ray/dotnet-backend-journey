
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        // Optional link to a manual inventory movement.
        public int? InventoryMovementId { get; set; }

        public InventoryMovement? InventoryMovement { get; set; }

        [EnumDataType(typeof(InventoryTransactionType))]
        public InventoryTransactionType TransactionType { get; set; }

        // Identifies which stock balance this transaction affects.
        // Default = Sellable for backward compatibility.
        [EnumDataType(typeof(InventoryStockType))]
        public InventoryStockType StockType { get; set; }
            = InventoryStockType.Sellable;

        // Positive = Stock In
        // Negative = Stock Out
        [Range(typeof(decimal), "-9999999999999999", "9999999999999999")]
        public decimal QuantityChange { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal PreviousStock { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal NewStock { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime TransactionDate { get; set; }
            = DateTime.UtcNow;
    }

    public enum InventoryTransactionType
    {
        StockIn = 1,
        StockOut = 2,
        Adjustment = 3,
        Sale = 4,
        SaleCancellation = 5
    }

    public enum InventoryStockType
    {
        Sellable = 1,
        Damaged = 2
    }
}
