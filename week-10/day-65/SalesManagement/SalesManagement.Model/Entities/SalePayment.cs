namespace SalesManagement.Model.Entities
{
    public class SalePayment
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public int PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}