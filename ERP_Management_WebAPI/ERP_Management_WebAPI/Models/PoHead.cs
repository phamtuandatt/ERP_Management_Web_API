using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoHead
{
    public int PoId { get; set; }

    public string? ProjectName { get; set; }

    public string? WorkorderNo { get; set; }

    public string? MprNo { get; set; }

    public string Pono { get; set; } = null!;

    public string? Prepared { get; set; }

    public string? Reviewed { get; set; }

    public string? Agreement { get; set; }

    public string? Approved { get; set; }

    public DateOnly? PoDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public int? Revise { get; set; }

    public int? SupplierId { get; set; }

    public string? ProjectCode { get; set; }

    public bool? IsImported { get; set; }

    public DateOnly? ImportedDate { get; set; }

    public string? PaymentTerm { get; set; }

    public virtual MprHeader? MprNoNavigation { get; set; }

    public virtual ICollection<PoDetail> PoDetails { get; set; } = new List<PoDetail>();

    public virtual ICollection<PoPaymentHistory> PoPaymentHistories { get; set; } = new List<PoPaymentHistory>();

    public virtual ICollection<PoPaymentSchedule> PoPaymentSchedules { get; set; } = new List<PoPaymentSchedule>();

    public virtual ICollection<PoReviseTransaction> PoReviseTransactions { get; set; } = new List<PoReviseTransaction>();

    public virtual ICollection<WarehouseImport> WarehouseImports { get; set; } = new List<WarehouseImport>();
}
