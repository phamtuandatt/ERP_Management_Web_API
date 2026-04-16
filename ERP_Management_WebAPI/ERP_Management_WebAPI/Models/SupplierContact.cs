using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class SupplierContact
{
    public int ContactId { get; set; }

    public int SupplierId { get; set; }

    public string? ContactPerson { get; set; }

    public string? Position { get; set; }

    public string? Department { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Mobile { get; set; }

    public bool? IsPrimary { get; set; }

    public string? Notes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
