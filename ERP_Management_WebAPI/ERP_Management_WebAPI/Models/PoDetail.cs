using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoDetail
{
    public int PoDetailId { get; set; }

    public int PoId { get; set; }

    public int? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public string? Asize { get; set; }

    public string? Bsize { get; set; }

    public string? Csize { get; set; }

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

    public string? Remarks { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? MprDetailId { get; set; }

    public int? SupplierId { get; set; }

    public virtual MprDetail? MprDetail { get; set; }

    public virtual PoHead Po { get; set; } = null!;
}
