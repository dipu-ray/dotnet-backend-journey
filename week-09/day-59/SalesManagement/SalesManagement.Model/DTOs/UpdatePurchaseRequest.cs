
namespace SalesManagement.Model.DTOs
{
    public class UpdatePurchaseRequest
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal Discount { get; set; }

        public string? Notes { get; set; }
    }
}
