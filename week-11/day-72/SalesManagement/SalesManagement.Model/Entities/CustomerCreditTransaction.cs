
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class CustomerCreditTransaction
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Range(1, int.MaxValue)]
        public int? SaleReturnId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // 1 = Credit, 2 = Debit
        [Range(1, 2)]
        public int TransactionType { get; set; }
    }
}
