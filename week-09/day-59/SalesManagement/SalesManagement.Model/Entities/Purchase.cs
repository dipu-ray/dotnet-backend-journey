
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class Purchase
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        // PAYMENT INFORMATION
        public decimal PaidAmount { get; set; } = 0;

        public decimal DueAmount => NetAmount - PaidAmount;

        public PurchasePaymentStatus PaymentStatus
        {
            get
            {
                if (PaidAmount <= 0)
                    return PurchasePaymentStatus.Unpaid;

                if (PaidAmount < NetAmount)
                    return PurchasePaymentStatus.PartiallyPaid;

                return PurchasePaymentStatus.Paid;
            }
        }

        public string? Notes { get; set; }

        // PURCHASE STATUS
        public PurchaseStatus Status { get; set; } = PurchaseStatus.Completed;

        // CANCELLATION INFORMATION
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }
    }
}
