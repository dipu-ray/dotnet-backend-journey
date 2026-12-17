
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class PurchaseResponseDto
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public DateTime PurchaseDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        // PAYMENT INFORMATION
        public decimal PaidAmount { get; set; }

        public decimal DueAmount { get; set; }

        public PurchasePaymentStatus PaymentStatus { get; set; }

        // PURCHASE PAYMENT HISTORY
        public List<PurchasePaymentResponseDto> Payments { get; set; } = new();

        public string? Notes { get; set; }

        // PURCHASE STATUS
        public PurchaseStatus Status { get; set; }

        // CANCELLATION INFORMATION
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        public List<PurchaseDetailResponseDto> Items { get; set; } = new();
    }

    public class PurchaseDetailResponseDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }

    // PURCHASE PAYMENT RESPONSE
    public class PurchasePaymentResponseDto
    {
        public int Id { get; set; }

        public PurchasePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}
