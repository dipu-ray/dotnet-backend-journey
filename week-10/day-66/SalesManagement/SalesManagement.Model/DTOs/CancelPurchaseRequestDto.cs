
namespace SalesManagement.Model.DTOs
{
    public class CancelPurchaseRequestDto
    {
        public string Reason { get; set; } = string.Empty;

        // 1 = Refund from Supplier
        // 2 = Keep as Supplier Advance
        public int SettlementType { get; set; }
    }
}
