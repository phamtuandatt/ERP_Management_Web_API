using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwMprFullInfo
{
    public string MprNo { get; set; } = null!;

    public string? ProjectName { get; set; }

    public string? Requestor { get; set; }

    public int? Rev { get; set; }

    public string? Status { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public int? ThicknessMm { get; set; }

    public int? DepthMm { get; set; }

    public int? CWidthMm { get; set; }

    public int? DWebMm { get; set; }

    public int? EFlangeMm { get; set; }

    public int? FLengthMm { get; set; }

    public string? Unit { get; set; }

    public int? QtyPerSheet { get; set; }

    public int? WeightKg { get; set; }

    public string? Remarks { get; set; }
}
