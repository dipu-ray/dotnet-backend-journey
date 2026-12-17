
using SalesManagement.Model.Enums;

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

        // PAYMENT INFORMATION
        public decimal PaidAmount { get; set; }

        public decimal DueAmount { get; set; }

        public SalePaymentStatus PaymentStatus { get; set; }

        // SALE PAYMENT HISTORY
        public List<SalePaymentResponseDto> Payments { get; set; } = new();

        public string? Notes { get; set; }

        // SALE STATUS
        public SaleStatus Status { get; set; }

        // CANCELLATION INFORMATION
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

    // SALE PAYMENT RESPONSE
    public class SalePaymentResponseDto
    {
        public int Id { get; set; }

        public SalePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}
