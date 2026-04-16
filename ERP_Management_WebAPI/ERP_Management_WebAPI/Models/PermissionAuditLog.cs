using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PermissionAuditLog
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? ChangedBy { get; set; }

    public string? ActionDetail { get; set; }

    public DateTime? ChangedAt { get; set; }
}
