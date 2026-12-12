
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class InvoiceResponseDto
    {
        // INVOICE INFORMATION
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }

        // CUSTOMER INFORMATION
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string? CustomerEmail { get; set; }
        public string? CustomerAddress { get; set; }

        // ITEM DETAILS
        public List<InvoiceItemDto> Items { get; set; } = new();

        // AMOUNT INFORMATION
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }

        public SalePaymentStatus PaymentStatus { get; set; }
        public SaleStatus Status { get; set; }

        // PAYMENT HISTORY
        public List<SalePaymentResponseDto> Payments { get; set; } = new();

        public string? Notes { get; set; }
    }

    public class InvoiceItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
