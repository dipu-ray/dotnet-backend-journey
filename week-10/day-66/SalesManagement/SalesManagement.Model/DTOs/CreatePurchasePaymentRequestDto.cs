
namespace SalesManagement.Model.DTOs
{
    public class CreatePurchasePaymentRequestDto
    {
        public decimal Amount { get; set; }

        public int PaymentMethod { get; set; }

        public string? Notes { get; set; }
    }
}
