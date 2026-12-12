
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class SupplierCreditTransaction
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        // Purchase থেকে Credit হলে PurchaseId থাকবে।
        // Purchase Payment থেকে Debit হলে এটি null থাকবে।
        public int? PurchaseId { get; set; }

        public decimal Amount { get; set; }

        public SupplierCreditTransactionType TransactionType { get; set; }
            = SupplierCreditTransactionType.Credit;

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string Description { get; set; } = string.Empty;
    }
}
