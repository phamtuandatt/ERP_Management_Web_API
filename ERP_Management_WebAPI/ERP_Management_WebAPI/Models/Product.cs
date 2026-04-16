using System;
using System.Collections.Generic;

namespace ERP_Management_WebAPI.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Des2 { get; set; }

    public string? Code { get; set; }

    public string? ProdMaterialCode { get; set; }

    public string? PictureLink { get; set; }

    public byte[]? Picture { get; set; }

    public string? AThinkness { get; set; }

    public string? BDepth { get; set; }

    public string? CWitdth { get; set; }

    public string? DWeb { get; set; }

    public string? EFlag { get; set; }

    public string? FLength { get; set; }

    public string? GWeight { get; set; }

    public string? UsedNote { get; set; }

    public int? ProdOriginId { get; set; }

    public int? ProdStandardId { get; set; }

    public int? ProdMaterialCateId { get; set; }

    public int? ProdMaterialId { get; set; }

    public int? ProdMaterialDetailId { get; set; }
}
