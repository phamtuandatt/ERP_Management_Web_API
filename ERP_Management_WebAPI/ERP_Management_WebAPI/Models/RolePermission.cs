using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class RolePermission
{
    public int RpId { get; set; }

    public int RoleId { get; set; }

    public int ModuleId { get; set; }

    public bool? CanView { get; set; }

    public bool? CanCreate { get; set; }

    public bool? CanEdit { get; set; }

    public bool? CanDelete { get; set; }

    public bool? CanExport { get; set; }

    public virtual Module Module { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
