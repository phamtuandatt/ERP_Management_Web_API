using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class Standard
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }
}
