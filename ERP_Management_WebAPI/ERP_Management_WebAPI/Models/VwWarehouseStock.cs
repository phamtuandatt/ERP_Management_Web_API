using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwWarehouseStock
{
    public int ImportId { get; set; }

    public string ImportNo { get; set; } = null!;

    public DateOnly ImportDate { get; set; }

    public string? ItemName { get; set; }

    public string? Material { get; set; }

    public string? Size { get; set; }

    public string? Unit { get; set; }

    public string? IdCode { get; set; }

    public string? Mtrno { get; set; }

    public string? Heatno { get; set; }

    public string? ProjectCode { get; set; }

    public string? WorkorderNo { get; set; }

    public string? Location { get; set; }

    public decimal QtyImport { get; set; }

    public decimal? WeightImport { get; set; }

    public decimal QtyExported { get; set; }

    public decimal WeightExported { get; set; }

    public decimal? QtyStock { get; set; }

    public decimal? WeightStock { get; set; }

    public string? Pono { get; set; }

    public string? MprNo { get; set; }

    public DateOnly? PoDate { get; set; }
}
