using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class SuppliersAudit
{
    public int AuditId { get; set; }

    public int? SupplierId { get; set; }

    public string? ActionType { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime? ChangedDate { get; set; }

    public virtual Supplier? Supplier { get; set; }
}
