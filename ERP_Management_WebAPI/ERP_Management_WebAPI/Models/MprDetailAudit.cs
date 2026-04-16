using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class MprDetailAudit
{
    public int AuditId { get; set; }

    public int? DetailId { get; set; }

    public int? MprId { get; set; }

    public string? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public decimal? ThicknessMm { get; set; }

    public decimal? DepthMm { get; set; }

    public decimal? FLengthMm { get; set; }

    public decimal? QtyPerSheet { get; set; }

    public decimal? WeightKg { get; set; }

    public string? ActionType { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime? ChangedDate { get; set; }

    public string? OldValueJson { get; set; }
}
