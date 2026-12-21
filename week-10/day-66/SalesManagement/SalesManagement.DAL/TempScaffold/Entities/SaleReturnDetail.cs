using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class SaleReturnDetail
{
    public int Id { get; set; }

    public int SaleReturnId { get; set; }

    public int SaleDetailId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public int Condition { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual SaleDetail SaleDetail { get; set; } = null!;

    public virtual SaleReturn SaleReturn { get; set; } = null!;
}
