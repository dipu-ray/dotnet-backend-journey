
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [Range(1, int.MaxValue)]
        public int UnitId { get; set; }

        public Unit? Unit { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal PurchasePrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal SellingPrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal StockQuantity { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
            = new List<PurchaseDetail>();
    }
}
