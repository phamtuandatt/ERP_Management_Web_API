using System.ComponentModel.DataAnnotations;

namespace ERP_Management_WebAPI.Models
{
    public class POByProjectModel
    {
        public int PO_ID { get; set; }
        public string? PONo { get; set; }
        public string? Project_Name { get; set; }
        public string? WorkOrderNo { get; set; }
        public string? MPR_No { get; set; }
        public DateTime? PO_Date { get; set; }
        public string? Status { get; set; }
        public decimal? Total_Amount { get; set; }
        public int? Total_Items { get; set; }
        public int? Total_Received { get; set; }
    }
}
