
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SaleReturn
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleId { get; set; }

        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal TotalReturnAmount { get; set; }

        // Payment method mapping will be verified from SaleService
        [Range(1, 4)]
        public int PaymentMethod { get; set; }

        [Required]
        [StringLength(500)]
        public string ReturnReason { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
