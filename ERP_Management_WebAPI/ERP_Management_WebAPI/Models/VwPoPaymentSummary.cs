using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwPoPaymentSummary
{
    public int PoId { get; set; }

    public string Pono { get; set; } = null!;

    public string? ProjectName { get; set; }

    public string? WorkorderNo { get; set; }

    public string? MprNo { get; set; }

    public int? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? SupplierShort { get; set; }

    public DateOnly? PoDate { get; set; }

    public decimal? TotalPoAmount { get; set; }

    public decimal TotalPlan { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal? AmountRemaining { get; set; }

    public decimal? PercentPaid { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public int IsOverdue { get; set; }

    public DateOnly? LastPaymentDate { get; set; }

    public DateOnly? NextDueDate { get; set; }

    public int TotalDots { get; set; }

    public int DoneDots { get; set; }
}
