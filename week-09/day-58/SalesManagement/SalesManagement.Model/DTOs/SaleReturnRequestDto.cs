
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.DTOs
{
    public class SaleReturnRequestDto
    {
        public int SaleId { get; set; }

        public ReturnPaymentMethod PaymentMethod { get; set; }

        public string ReturnReason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public List<SaleReturnItemRequestDto> Items { get; set; } = new();
    }

    public class SaleReturnItemRequestDto
    {
        public int SaleDetailId { get; set; }

        public decimal Quantity { get; set; }

        public ReturnCondition Condition { get; set; }
    }
}
