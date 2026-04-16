using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class ProjectInfo
{
    public int Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string ProjectCode { get; set; } = null!;

    public string? WorkorderNo { get; set; }

    public string? Customer { get; set; }

    public decimal? Pjweight { get; set; }

    public decimal? Pjbudget { get; set; }

    public string? Pocode { get; set; }

    public string? Mprcode { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public string? PoLink { get; set; }

    public string? RirLink { get; set; }

    public string? MprLink { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? PnkLink { get; set; }

    public string? InvLink { get; set; }

    public string? DeliveryNoteLink { get; set; }
}
