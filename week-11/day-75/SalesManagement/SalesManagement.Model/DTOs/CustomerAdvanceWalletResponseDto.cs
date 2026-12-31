
namespace SalesManagement.Model.DTOs
{
    public class CustomerAdvanceWalletResponseDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public decimal AvailableBalance { get; set; }

        public decimal TotalOpeningBalanceCredit { get; set; }

        public decimal TotalAdvanceReceived { get; set; }

        public decimal TotalAdvanceAdjusted { get; set; }

        public decimal TotalReturnCredit { get; set; }

        public decimal TotalCancellationRestore { get; set; }

        public decimal TotalCancellationCredit { get; set; }

        public decimal TotalManualDebit { get; set; }

        public decimal TotalManualCredit { get; set; }

        public List<CustomerAdvanceWalletEntryDto> Transactions { get; set; }
            = new();
    }
}
