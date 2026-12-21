
namespace SalesManagement.Model.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        public string? Notes { get; set; }

        // Sale Cancellation
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        // Sale Status
        public int Status { get; set; } = 1;

        // Payment
        public decimal PaidAmount { get; set; }
    }
}
