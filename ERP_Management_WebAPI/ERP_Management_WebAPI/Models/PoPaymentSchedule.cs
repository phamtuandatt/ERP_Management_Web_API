using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoPaymentSchedule
{
    public int ScheduleId { get; set; }

    public int PoId { get; set; }

    public int DotTt { get; set; }

    public string PaymentType { get; set; } = null!;

    public string PayMethod { get; set; } = null!;

    public decimal? PercentTt { get; set; }

    public decimal AmountPlan { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? DeliveryRef { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public virtual PoHead Po { get; set; } = null!;

    public virtual ICollection<PoPaymentHistory> PoPaymentHistories { get; set; } = new List<PoPaymentHistory>();
}
