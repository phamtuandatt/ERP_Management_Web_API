using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class LoginLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string Username { get; set; } = null!;

    public DateTime? LoginTime { get; set; }

    public bool? IsSuccess { get; set; }

    public string? IpNote { get; set; }

    public string? FailReason { get; set; }

    public virtual User? User { get; set; }
}
