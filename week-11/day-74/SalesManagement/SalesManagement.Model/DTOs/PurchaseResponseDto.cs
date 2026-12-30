namespace SalesManagement.Model.DTOs
{
    public class PurchaseResponseDto
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public DateTime PurchaseDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal NetAmount { get; set; }

        // Actual payment made to supplier
        public decimal PaidAmount { get; set; }

        // Amount adjusted from existing supplier advance
        public decimal AdvanceAdjustedAmount { get; set; }

        // Amount adjusted against outstanding due through purchase returns
        public decimal ReturnDueAdjustedAmount { get; set; }

        // Cancelled Purchase হলে DueAmount 0 হবে
        public decimal DueAmount =>
            Status == 2
                ? 0
                : NetAmount
                    - PaidAmount
                    - AdvanceAdjustedAmount
                    - ReturnDueAdjustedAmount;

        public string? Notes { get; set; }

        // 1 = Active
        // 2 = Cancelled
        public int Status { get; set; }

        public List<PurchaseItemResponseDto> Items { get; set; } = new();
    }
}