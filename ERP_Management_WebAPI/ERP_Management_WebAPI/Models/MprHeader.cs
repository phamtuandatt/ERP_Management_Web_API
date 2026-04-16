using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class MprHeader
{
    public int MprId { get; set; }

    public string MprNo { get; set; } = null!;

    public string? ProjectName { get; set; }

    public string? ProjectCode { get; set; }

    public string? Department { get; set; }

    public string? Requestor { get; set; }

    public int? Rev { get; set; }

    public DateOnly? RequiredDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public virtual ICollection<MprDetail> MprDetails { get; set; } = new List<MprDetail>();

    public virtual ICollection<PoHead> PoHeads { get; set; } = new List<PoHead>();
}
