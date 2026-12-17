
namespace SalesManagement.Model.DTOs
{
    public class UpdateSaleRequest
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal Discount { get; set; }

        public string? Notes { get; set; }
    }
}
