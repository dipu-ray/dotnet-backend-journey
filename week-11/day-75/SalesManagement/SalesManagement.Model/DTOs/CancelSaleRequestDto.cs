using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CancelSaleRequestDto
    {
        // 1 = Full Refund
        // 2 = Partial Refund + Cancellation Fee
        // 3 = Customer Credit
        // 4 = Zero Paid Cancellation

        [Range(1, 4)]
        public int SettlementType { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal CancellationFee { get; set; }

        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        public int? RefundPaymentMethod { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}