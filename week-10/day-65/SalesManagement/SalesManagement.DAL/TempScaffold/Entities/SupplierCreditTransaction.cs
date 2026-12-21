using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class SupplierCreditTransaction
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int? PurchaseId { get; set; }

    public decimal Amount { get; set; }

    public int TransactionType { get; set; }

    public DateTime TransactionDate { get; set; }

    public string Description { get; set; } = null!;

    public virtual Purchase? Purchase { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
