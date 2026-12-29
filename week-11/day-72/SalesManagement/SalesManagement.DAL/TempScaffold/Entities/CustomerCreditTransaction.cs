using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class CustomerCreditTransaction
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int? SaleReturnId { get; set; }

    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; }

    public string Description { get; set; } = null!;

    public int TransactionType { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual SaleReturn? SaleReturn { get; set; }
}
