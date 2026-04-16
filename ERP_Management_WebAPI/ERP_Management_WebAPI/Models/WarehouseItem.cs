using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class WarehouseItem
{
    public int ItemId { get; set; }

    public string ItemCode { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string? Material { get; set; }

    public string? Size { get; set; }

    public string? Unit { get; set; }

    public decimal? WeightPerUnit { get; set; }

    public string? Category { get; set; }

    public string? Notes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }
}
