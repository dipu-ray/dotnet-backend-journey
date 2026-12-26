
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreateSupplierRequestDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        // Positive = Opening Payable
        // Negative = Opening Advance
        [Range(typeof(decimal), "-9999999999999999", "9999999999999999")]
        public decimal OpeningBalance { get; set; } = 0;
    }
}
