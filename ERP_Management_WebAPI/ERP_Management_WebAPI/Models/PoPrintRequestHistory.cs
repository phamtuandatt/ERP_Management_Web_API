using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoPrintRequestHistory
{
    public int PrintId { get; set; }

    public string Pono { get; set; } = null!;

    public string? ProjectName { get; set; }

    public int DotTt { get; set; }

    public string? DotLabel { get; set; }

    public decimal AmountNet { get; set; }

    public decimal AmountVat { get; set; }

    public decimal AmountTotal { get; set; }

    public string? PrintedBy { get; set; }

    public DateTime PrintedDate { get; set; }

    public string? SupplierShort { get; set; }
}
