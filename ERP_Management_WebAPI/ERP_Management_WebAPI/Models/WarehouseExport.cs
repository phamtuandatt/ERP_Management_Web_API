using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class WarehouseExport
{
    public int ExportId { get; set; }

    public string ExportNo { get; set; } = null!;

    public DateOnly ExportDate { get; set; }

    public int? ImportId { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public string? Size { get; set; }

    public string? Unit { get; set; }

    public decimal QtyExport { get; set; }

    public decimal? WeightKg { get; set; }

    public string? IdCode { get; set; }

    public string? ProjectCode { get; set; }

    public string? WorkorderNo { get; set; }

    public string? ExportTo { get; set; }

    public string? Purpose { get; set; }

    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? WarehouseId { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
