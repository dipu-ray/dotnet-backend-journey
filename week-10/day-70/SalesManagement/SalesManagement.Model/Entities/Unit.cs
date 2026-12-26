using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class Unit
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ShortName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}