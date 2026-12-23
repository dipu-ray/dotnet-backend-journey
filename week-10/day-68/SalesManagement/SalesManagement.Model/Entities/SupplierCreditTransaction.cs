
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

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        // TransactionType mapping will be verified from SupplierService
        [Range(1, 2)]
        public int TransactionType { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
