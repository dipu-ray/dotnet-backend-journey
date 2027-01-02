
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SaleCancellation
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleId { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        // Settlement Type:
        // 1 = Full Refund
        // 2 = Partial Refund + Cancellation Fee
        // 3 = Customer Credit
        // 4 = No External Payment / Zero Paid Cancellation
        [Range(1, 4)]
        public int SettlementType { get; set; }

        public decimal ExternalPaidAmount { get; set; }

        public decimal RefundAmount { get; set; }

        public decimal CancellationFee { get; set; }

        public decimal CustomerCreditAmount { get; set; }

        public decimal RestoredAdvanceAmount { get; set; }

        public decimal VoidedDueAmount { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CancelledAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Sale Sale { get; set; } = null!;

        public Customer Customer { get; set; } = null!;
    }
}
