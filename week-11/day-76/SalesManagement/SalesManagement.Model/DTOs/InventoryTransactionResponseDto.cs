namespace SalesManagement.Model.DTOs
{
    public class InventoryTransactionResponseDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public int TransactionType { get; set; }

        public int StockType { get; set; }

        public decimal QuantityChange { get; set; }

        public decimal PreviousStock { get; set; }

        public decimal NewStock { get; set; }

        public string? Remarks { get; set; }

        public DateTime TransactionDate { get; set; }
    }
}