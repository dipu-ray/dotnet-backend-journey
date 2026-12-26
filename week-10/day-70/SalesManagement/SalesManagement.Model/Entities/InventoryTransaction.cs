
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [EnumDataType(typeof(InventoryTransactionType))]
        public InventoryTransactionType TransactionType { get; set; }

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
}
