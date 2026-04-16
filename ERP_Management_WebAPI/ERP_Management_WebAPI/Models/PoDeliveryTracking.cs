using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class PoDeliveryTracking
{
    public int TrackId { get; set; }

    public string? Pono { get; set; }

    public DateOnly? ExpDelivery { get; set; }

    public string? GhiChu { get; set; }

    public string? Status { get; set; }

    public string? ReceiverNote { get; set; }

    public DateTime? CreatedDate { get; set; }
}
