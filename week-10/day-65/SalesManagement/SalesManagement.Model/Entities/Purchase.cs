
namespace SalesManagement.Model.Entities
{
    public class Purchase
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public string? Notes { get; set; }

        public int Status { get; set; } = 1;

        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }
    }
}
