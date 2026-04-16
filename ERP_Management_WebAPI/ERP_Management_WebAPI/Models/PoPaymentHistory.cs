using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoPaymentHistory
{
    public int PaymentId { get; set; }

    public int? ScheduleId { get; set; }

    public int PoId { get; set; }

    public int? SupplierId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal AmountPaid { get; set; }

    public string? PaymentMethod { get; set; }

    public string? BankName { get; set; }

    public string? TransactionNo { get; set; }

    public string? Currency { get; set; }

    public decimal? ExchangeRate { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public virtual PoHead Po { get; set; } = null!;

    public virtual PoPaymentSchedule? Schedule { get; set; }
}
