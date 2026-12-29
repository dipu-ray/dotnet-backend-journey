using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class Sale
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int CustomerId { get; set; }

    public DateTime SaleDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal Discount { get; set; }

    public decimal NetAmount { get; set; }

    public string? Notes { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    public int Status { get; set; }

    public decimal PaidAmount { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();

    public virtual ICollection<SalePayment> SalePayments { get; set; } = new List<SalePayment>();

    public virtual ICollection<SaleReturn> SaleReturns { get; set; } = new List<SaleReturn>();
}
