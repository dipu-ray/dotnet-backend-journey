
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class Supplier
    {
        public int Id { get; set; }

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

        public decimal OpeningBalance { get; set; } = 0;

        // Navigation Property
        public ICollection<Purchase> Purchases { get; set; }
            = new List<Purchase>();
    }
}
