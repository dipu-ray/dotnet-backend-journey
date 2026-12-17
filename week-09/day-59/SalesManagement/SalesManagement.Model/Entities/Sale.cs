
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        // PAYMENT INFORMATION
        public decimal PaidAmount { get; set; } = 0;

        public decimal DueAmount => NetAmount - PaidAmount;

        public SalePaymentStatus PaymentStatus
        {
            get
            {
                if (PaidAmount <= 0)
                    return SalePaymentStatus.Unpaid;

                if (PaidAmount < NetAmount)
                    return SalePaymentStatus.PartiallyPaid;

                return SalePaymentStatus.Paid;
            }
        }

        public string? Notes { get; set; }

        // Sale Status
        public SaleStatus Status { get; set; } = SaleStatus.Completed;

        // Cancellation Information
        public string? CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }
    }
}
