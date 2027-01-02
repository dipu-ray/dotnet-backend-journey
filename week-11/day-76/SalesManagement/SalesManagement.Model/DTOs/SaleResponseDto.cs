
namespace SalesManagement.Model.DTOs
{
    public class SaleResponseDto
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        // Actual payment received from customer
        public decimal PaidAmount { get; set; }

        // Amount adjusted from Customer Advance Wallet
        public decimal AdvanceAdjustedAmount { get; set; }

        // Amount adjusted against customer due through Sale Returns
        public decimal DueAdjustedAmount { get; set; }

        // Outstanding amount after payments, wallet adjustment,
        // and sale return due adjustments
        public decimal DueAmount =>
            Math.Max(
                0,
                NetAmount
                - PaidAmount
                - AdvanceAdjustedAmount
                - DueAdjustedAmount
            );

        public string? Notes { get; set; }

        public int Status { get; set; }

        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        public List<SaleDetailResponseDto> Items { get; set; } = new();
    }

    public class SaleDetailResponseDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
