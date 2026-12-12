
using SalesManagement.Model.Enums;

namespace SalesManagement.Model.Entities
{
    public class CustomerCreditTransaction
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        // Return থেকে Credit হলে SaleReturnId থাকবে।
        // Sale Payment থেকে Debit হলে এটি null থাকবে।
        public int? SaleReturnId { get; set; }

        public decimal Amount { get; set; }

        public CustomerCreditTransactionType TransactionType { get; set; }
            = CustomerCreditTransactionType.Credit;

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string Description { get; set; } = string.Empty;
    }
}
