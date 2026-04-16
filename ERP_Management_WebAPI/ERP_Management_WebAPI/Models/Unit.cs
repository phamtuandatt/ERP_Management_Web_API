using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class Unit
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? UnitPrice { get; set; }
}
