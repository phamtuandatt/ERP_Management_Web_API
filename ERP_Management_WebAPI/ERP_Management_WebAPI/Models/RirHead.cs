using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class RirHead
{
    public int RirId { get; set; }

    public string RirNo { get; set; } = null!;

    public DateOnly? IssueDate { get; set; }

    public string? ProjectName { get; set; }

    public string? WorkorderNo { get; set; }

    public string? MprNo { get; set; }

    public string? Customer { get; set; }

    public string? Pono { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<RirDetail> RirDetails { get; set; } = new List<RirDetail>();
}
