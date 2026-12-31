
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SupplierCreditTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int? PurchaseId { get; set; }

        [Range(1, int.MaxValue)]
        public int? PurchaseReturnId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        // 1 = Purchase Payable Created
        // 2 = Supplier Payment
        // 3 = Purchase Payable Reversed
        // 4 = Supplier Refund Received
        // 5 = Supplier Advance Created
        [Range(1, 5)]
        public int TransactionType { get; set; }

        public DateTime TransactionDate { get; set; }
            = DateTime.UtcNow;

        [Required]
        [StringLength(500)]
        public string Description { get; set; }
            = string.Empty;
    }
}
