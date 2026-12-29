
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SalePayment
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleId { get; set; }

        // Payment method mapping will be verified from SaleService
        [Range(1, 4)]
        public int PaymentMethod { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
