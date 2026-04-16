using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class MaterialDetail
{
    public int MaterialDetailId { get; set; }

    public string? MaterialDetailNumber { get; set; }

    public string? MaterialDetailName { get; set; }

    public string? MaterialDetailCode { get; set; }

    public string? ItemCodeExisted { get; set; }
}
