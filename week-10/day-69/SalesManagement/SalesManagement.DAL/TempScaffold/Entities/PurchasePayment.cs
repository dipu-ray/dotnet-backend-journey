using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class PurchasePayment
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public int PaymentMethod { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public string? Notes { get; set; }

    public virtual Purchase Purchase { get; set; } = null!;
}
