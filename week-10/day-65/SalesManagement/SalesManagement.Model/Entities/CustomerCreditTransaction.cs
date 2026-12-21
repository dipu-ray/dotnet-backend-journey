namespace SalesManagement.Model.Entities
{
    public class CustomerCreditTransaction
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int? SaleReturnId { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public int TransactionType { get; set; }
    }
}