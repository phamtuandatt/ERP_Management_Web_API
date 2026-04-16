using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class MaterialCategory
{
    public int CatId { get; set; }

    public string CatName { get; set; } = null!;

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
