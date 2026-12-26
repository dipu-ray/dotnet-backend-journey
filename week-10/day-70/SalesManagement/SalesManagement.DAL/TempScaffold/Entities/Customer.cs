using System;
using System.Collections.Generic;

namespace SalesManagement.DAL.TempScaffold.Entities;

public partial class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public decimal OpeningBalance { get; set; }

    public virtual ICollection<CustomerCreditTransaction> CustomerCreditTransactions { get; set; } = new List<CustomerCreditTransaction>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
