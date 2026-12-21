
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.Entities
{
    public class SaleReturnDetail
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleReturnId { get; set; }

        [Range(1, int.MaxValue)]
        public int SaleDetailId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal TotalPrice { get; set; }

        // 1 = Normal
        // 2 = Damaged
        [Range(1, 2)]
        public int Condition { get; set; }
    }
}
