using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class UserDetailedPermission
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string ModuleCode { get; set; } = null!;

    public string ActionName { get; set; } = null!;

    public bool IsGranted { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
