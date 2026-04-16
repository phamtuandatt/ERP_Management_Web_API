using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class RirDetail
{
    public int RirDetailId { get; set; }

    public int RirId { get; set; }

    public int? PoDetailId { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public string? Size { get; set; }

    public string? Unit { get; set; }

    public int? QtyPerSheet { get; set; }

    public string? Mtrno { get; set; }

    public string? Heatno { get; set; }

    public DateTime? CreatedDate { get; set; }

    public decimal? QtyRequired { get; set; }

    public decimal? QtyReceived { get; set; }

    public string? InspectResult { get; set; }

    public string? IdCode { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual RirHead Rir { get; set; } = null!;
}
