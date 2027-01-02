
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SaleAdvanceAdjustment
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleId { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerAdvanceTransactionId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Sale Sale { get; set; } = null!;

        public Customer Customer { get; set; } = null!;

        public CustomerAdvanceTransaction CustomerAdvanceTransaction { get; set; } = null!;
    }
}
