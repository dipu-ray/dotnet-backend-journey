
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class SalePayment
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public SalePaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}
