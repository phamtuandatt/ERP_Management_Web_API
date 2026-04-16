using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class MprDetail
{
    public int DetailId { get; set; }

    public int MprId { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? Material { get; set; }

    public int? ThicknessMm { get; set; }

    public int? DepthMm { get; set; }

    public int? CWidthMm { get; set; }

    public int? DWebMm { get; set; }

    public int? EFlangeMm { get; set; }

    public int? FLengthMm { get; set; }

    public string? UsageLocation { get; set; }

    public string? MpsInfo { get; set; }

    public string? Rev { get; set; }

    public DateOnly? DwgBoqReceiveDate { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? Unit { get; set; }

    public int QtyPerSheet { get; set; }

    public decimal? WeightKg { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual MprHeader Mpr { get; set; } = null!;

    public virtual ICollection<PoDetail> PoDetails { get; set; } = new List<PoDetail>();
}
