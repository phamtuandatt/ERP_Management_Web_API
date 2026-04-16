using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class RoleDetailedPermission
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    public string ModuleCode { get; set; } = null!;

    public string ActionName { get; set; } = null!;

    public bool IsGranted { get; set; }
}
