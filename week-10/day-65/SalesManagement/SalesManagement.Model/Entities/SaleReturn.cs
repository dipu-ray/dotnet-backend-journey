namespace SalesManagement.Model.Entities
{
    public class SaleReturn
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        public int PaymentMethod { get; set; }

        public string ReturnReason { get; set; } = string.Empty;

        public string? Notes { get; set; }
    }
}