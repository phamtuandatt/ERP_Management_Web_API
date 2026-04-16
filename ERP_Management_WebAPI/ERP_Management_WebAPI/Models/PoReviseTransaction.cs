using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoReviseTransaction
{
    public int PoTransId { get; set; }

    public int? PoId { get; set; }

    public int? ItemNo { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime? TransDate { get; set; }

    public string? ColumnNameChange { get; set; }

    public string? OldJsonValue { get; set; }

    public virtual PoHead? Po { get; set; }
}
