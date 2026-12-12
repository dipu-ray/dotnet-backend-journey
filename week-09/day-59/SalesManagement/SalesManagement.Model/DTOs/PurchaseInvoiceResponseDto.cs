
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class PurchaseInvoiceResponseDto
    {
        // INVOICE INFORMATION
        public int PurchaseId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime PurchaseDate { get; set; }

        // SUPPLIER INFORMATION
        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public string SupplierPhone { get; set; } = string.Empty;

        public string? SupplierEmail { get; set; }

        public string? SupplierAddress { get; set; }

        // ITEM DETAILS
        public List<PurchaseInvoiceItemDto> Items { get; set; } = new();

        // AMOUNT INFORMATION
        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal DueAmount { get; set; }

        public PurchasePaymentStatus PaymentStatus { get; set; }

        public PurchaseStatus Status { get; set; }

        // PAYMENT HISTORY
        public List<PurchasePaymentResponseDto> Payments { get; set; } = new();

        public string? Notes { get; set; }
    }

    public class PurchaseInvoiceItemDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
