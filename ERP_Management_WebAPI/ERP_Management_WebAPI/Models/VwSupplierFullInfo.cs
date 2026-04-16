using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class VwSupplierFullInfo
{
    public int SupplierId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? ShortName { get; set; }

    public string? SupplierType { get; set; }

    public string? Cert { get; set; }

    public string? Email { get; set; }

    public string? ContactPerson { get; set; }

    public string? ContactPhone { get; set; }

    public string? CompanyAddress { get; set; }

    public string? BankAccount { get; set; }

    public string? BankName { get; set; }

    public string? TaxCode { get; set; }

    public string? Website { get; set; }

    public string? Notes { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public int? TotalContacts { get; set; }

    public int? TotalCertificates { get; set; }

    public int? TotalBankAccounts { get; set; }
}
