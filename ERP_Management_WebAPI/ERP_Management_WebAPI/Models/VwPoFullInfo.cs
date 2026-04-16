using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwPoFullInfo
{
    public int PoId { get; set; }

    public string Pono { get; set; } = null!;

    public string? ProjectName { get; set; }

    public string? WorkorderNo { get; set; }

    public string? MprNo { get; set; }

    public string? Prepared { get; set; }

    public string? Reviewed { get; set; }

    public string? Agreement { get; set; }

    public string? Approved { get; set; }

    public DateOnly? PoDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? PoDetailId { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public decimal? Asize { get; set; }

    public decimal? Bsize { get; set; }

    public decimal? Csize { get; set; }

    public int? QtyPerSheet { get; set; }

    public string? Unit { get; set; }

    public decimal? WeightKg { get; set; }

    public string? Mpsno { get; set; }

    public DateOnly? RequestDay { get; set; }

    public string? DeliveryLocation { get; set; }

    public decimal? Price { get; set; }

    public decimal? Amount { get; set; }

    public int? Received { get; set; }

    public decimal? Vat { get; set; }

    public int? Remaining { get; set; }

    public string? Remarks { get; set; }
}
