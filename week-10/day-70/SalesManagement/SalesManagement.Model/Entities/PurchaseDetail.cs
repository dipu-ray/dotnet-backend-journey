
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class PurchaseDetail
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int PurchaseId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal TotalPrice { get; set; }

        // Navigation Properties
        public Purchase? Purchase { get; set; }

        public Product? Product { get; set; }
    }
}
