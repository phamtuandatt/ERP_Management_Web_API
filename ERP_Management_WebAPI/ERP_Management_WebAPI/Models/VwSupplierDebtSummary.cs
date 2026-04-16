using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwSupplierDebtSummary
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? SupplierShort { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int TotalPo { get; set; }

    public decimal TotalPoValue { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal? TotalDebt { get; set; }

    public int OverduePoCount { get; set; }
}
