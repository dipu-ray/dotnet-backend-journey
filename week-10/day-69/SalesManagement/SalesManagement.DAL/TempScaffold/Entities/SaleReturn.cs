using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class SaleReturn
{
    public int Id { get; set; }

    public int SaleId { get; set; }

    public DateTime ReturnDate { get; set; }

    public decimal TotalReturnAmount { get; set; }

    public int PaymentMethod { get; set; }

    public string ReturnReason { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual ICollection<CustomerCreditTransaction> CustomerCreditTransactions { get; set; } = new List<CustomerCreditTransaction>();

    public virtual Sale Sale { get; set; } = null!;

    public virtual ICollection<SaleReturnDetail> SaleReturnDetails { get; set; } = new List<SaleReturnDetail>();
}
