
namespace SalesManagement.Model.DTOs
{
    public class PurchasePaymentResponseDto
    {
        public int Id { get; set; }

        public int PurchaseId { get; set; }

        public decimal Amount { get; set; }

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        public int PaymentMethod { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}
