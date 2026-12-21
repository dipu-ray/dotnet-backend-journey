
namespace SalesManagement.Model.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public Product? Product { get; set; }

        public InventoryTransactionType TransactionType { get; set; }

        // Positive = Stock In
        // Negative = Stock Out
        public decimal QuantityChange { get; set; }

        public decimal PreviousStock { get; set; }

        public decimal NewStock { get; set; }

        public string? Remarks { get; set; }

        public DateTime TransactionDate { get; set; }
            = DateTime.UtcNow;
    }

    public enum InventoryTransactionType
    {
        StockIn = 1,
        StockOut = 2,
        Adjustment = 3
    }
}
