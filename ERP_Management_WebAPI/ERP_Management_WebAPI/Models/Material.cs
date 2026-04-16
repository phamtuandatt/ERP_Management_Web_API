using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class Material
{
    public int MaterialId { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string? MaterialName { get; set; }

    public string? Specifications { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int CatId { get; set; }

    public int? UnitId { get; set; }

    public virtual MaterialCategory Cat { get; set; } = null!;
}
