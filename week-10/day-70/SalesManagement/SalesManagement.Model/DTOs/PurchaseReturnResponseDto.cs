
namespace SalesManagement.Model.DTOs
{
    public class PurchaseReturnResponseDto
    {
        public int Id { get; set; }

        public int PurchaseId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        // Amount adjusted against supplier's outstanding due
        public decimal DueAdjustedAmount { get; set; }

        // Remaining amount after adjusting supplier due
        public decimal RemainingSettlementAmount =>
            TotalReturnAmount - DueAdjustedAmount;

        // 1 = Refund
        // 2 = Supplier Credit / Advance
        public int SettlementType { get; set; }

        public string ReturnReason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public List<PurchaseReturnItemResponseDto> Items { get; set; } = new();
    }

    public class PurchaseReturnItemResponseDto
    {
        public int Id { get; set; }

        public int PurchaseDetailId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        // 1 = Normal
        // 2 = Damaged
        public int Condition { get; set; }
    }
}
