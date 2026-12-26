
namespace SalesManagement.Model.DTOs
{
    public class SaleReturnResponseDto
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        // Amount adjusted against customer's outstanding due
        public decimal DueAdjustedAmount { get; set; }

        // Remaining amount to be refunded to customer
        public decimal RefundAmount =>
            TotalReturnAmount - DueAdjustedAmount;

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        public int PaymentMethod { get; set; }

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

        public string ProductCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        // 1 = Normal, 2 = Damaged
        public int Condition { get; set; }
    }
}
