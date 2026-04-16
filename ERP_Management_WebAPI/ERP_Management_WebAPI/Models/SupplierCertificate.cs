using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class SupplierCertificate
{
    public int CertId { get; set; }

    public int SupplierId { get; set; }

    public string? CertName { get; set; }

    public string? CertNumber { get; set; }

    public DateOnly? IssueDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? IssuedBy { get; set; }

    public string? CertFilePath { get; set; }

    public string? Notes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
