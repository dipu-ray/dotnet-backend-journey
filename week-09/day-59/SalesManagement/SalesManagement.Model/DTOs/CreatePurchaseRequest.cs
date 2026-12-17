
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class CreatePurchaseRequest
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal Discount { get; set; }

        public string? Notes { get; set; }

        public List<CreatePurchaseDetailRequest> Items { get; set; } = new();

        // PURCHASE PAYMENT INFORMATION
        public List<CreatePurchasePaymentRequest> Payments { get; set; } = new();
    }

    public class CreatePurchaseDetailRequest
    {
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }

    public class CreatePurchasePaymentRequest
    {
        public PurchasePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }
    }
}
