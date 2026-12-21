namespace SalesManagement.Model.Entities
{
    public class SaleReturnDetail
    {
        public int Id { get; set; }

        public int SaleReturnId { get; set; }

        public int SaleDetailId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public int Condition { get; set; }
    }
}