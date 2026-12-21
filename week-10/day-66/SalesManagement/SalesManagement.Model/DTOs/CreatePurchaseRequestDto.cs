
namespace SalesManagement.Model.DTOs
{
    public class CreatePurchaseRequestDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        public decimal Discount { get; set; } = 0;

        // Actual payment made to supplier
        public decimal PaidAmount { get; set; } = 0;

        // Existing supplier advance adjusted against this purchase
        public decimal AdvanceAdjustedAmount { get; set; } = 0;

        public int PaymentMethod { get; set; } = 1;

        public string? PaymentNotes { get; set; }

        public string? Notes { get; set; }

        public List<CreatePurchaseItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseItemDto
    {
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
