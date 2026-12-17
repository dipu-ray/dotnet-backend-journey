
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class CreateSaleRequest
    {
        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal Discount { get; set; }

        public string? Notes { get; set; }

        public List<CreateSaleDetailRequest> Items { get; set; } = new();

        // SALE PAYMENT INFORMATION
        public List<CreateSalePaymentRequest> Payments { get; set; } = new();
    }

    public class CreateSaleDetailRequest
    {
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }

    public class CreateSalePaymentRequest
    {
        public SalePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }
    }
}
