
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

        // Outstanding amount
        public decimal DueAmount => NetAmount - PaidAmount;

        public string? Notes { get; set; }

        // 1 = Active
        // Other status values are managed by Sales business logic
        public int Status { get; set; }

        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        public List<SaleDetailResponseDto> Items { get; set; } = new();
    }

    public class SaleDetailResponseDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
