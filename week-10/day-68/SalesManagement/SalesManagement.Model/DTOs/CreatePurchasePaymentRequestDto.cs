
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreatePurchasePaymentRequestDto
    {
        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        [Range(1, 4)]
        public int PaymentMethod { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
