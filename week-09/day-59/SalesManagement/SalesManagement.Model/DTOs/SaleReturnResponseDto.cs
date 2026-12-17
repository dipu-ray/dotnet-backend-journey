
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class SaleReturnResponseDto
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        public ReturnPaymentMethod PaymentMethod { get; set; }

        public string ReturnReason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public List<SaleReturnItemResponseDto> Items { get; set; } = new();
    }

    public class SaleReturnItemResponseDto
    {
        public int Id { get; set; }

        public int SaleDetailId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal AllocatedDiscount { get; set; }

        public decimal TotalPrice { get; set; }

        public ReturnCondition Condition { get; set; }
    }
}
