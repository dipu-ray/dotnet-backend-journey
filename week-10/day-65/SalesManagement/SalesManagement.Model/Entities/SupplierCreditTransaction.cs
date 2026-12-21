namespace SalesManagement.Model.Entities
{
    public class SupplierCreditTransaction
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public int? PurchaseId { get; set; }

        public decimal Amount { get; set; }

        public int TransactionType { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}