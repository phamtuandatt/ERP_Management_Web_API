using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class WarehouseImport
{
    public int ImportId { get; set; }

    public string ImportNo { get; set; } = null!;

    public DateOnly ImportDate { get; set; }

    public int? PoId { get; set; }

    public int? PoDetailId { get; set; }

    public int? RirId { get; set; }

    public int? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public string? Size { get; set; }

    public string? Unit { get; set; }

    public decimal QtyImport { get; set; }

    public decimal? WeightKg { get; set; }

    public string? IdCode { get; set; }

    public string? Mtrno { get; set; }

    public string? Heatno { get; set; }

    public string? ProjectCode { get; set; }

    public string? WorkorderNo { get; set; }

    public string? Location { get; set; }

    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? WarehouseId { get; set; }

    public string? ItemCode { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? QcCode { get; set; }

    public string? QcStatus { get; set; }

    public virtual PoHead? Po { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
