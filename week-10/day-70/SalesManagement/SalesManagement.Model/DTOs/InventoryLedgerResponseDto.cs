namespace SalesManagement.Model.DTOs
{
    public class InventoryLedgerResponseDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal OpeningStock { get; set; }
        public decimal TotalStockIn { get; set; }
        public decimal TotalStockOut { get; set; }
        public decimal TotalAdjustment { get; set; }
        public decimal ClosingStock { get; set; }
    }
}