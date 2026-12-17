
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class PurchasePayment
    {
        public int Id { get; set; }

        public int PurchaseId { get; set; }

        public PurchasePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}
