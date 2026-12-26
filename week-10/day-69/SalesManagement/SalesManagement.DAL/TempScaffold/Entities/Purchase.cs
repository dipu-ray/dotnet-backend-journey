using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class Purchase
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public DateTime PurchaseDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal Discount { get; set; }

    public decimal NetAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public string? Notes { get; set; }

    public int Status { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();

    public virtual ICollection<PurchasePayment> PurchasePayments { get; set; } = new List<PurchasePayment>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplierCreditTransaction> SupplierCreditTransactions { get; set; } = new List<SupplierCreditTransaction>();
}
