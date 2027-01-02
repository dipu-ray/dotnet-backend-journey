
namespace SalesManagement.Model.DTOs
{
    public class CustomerAdvanceWalletEntryDto
    {
        public int Id { get; set; }

        public DateTime TransactionDate { get; set; }

        public int TransactionType { get; set; }

        public string TransactionTypeName { get; set; } = string.Empty;

        public string ReferenceNumber { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Credit { get; set; }

        public decimal Debit { get; set; }

        public decimal Balance { get; set; }
    }
}
