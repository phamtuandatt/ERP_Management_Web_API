using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class SupplierBankAccount
{
    public int BankAccountId { get; set; }

    public int SupplierId { get; set; }

    public string? BankAccount { get; set; }

    public string? BankName { get; set; }

    public string? BankBranch { get; set; }

    public string? AccountHolder { get; set; }

    public string? Currency { get; set; }

    public bool? IsPrimary { get; set; }

    public string? Notes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
