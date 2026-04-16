using System.ComponentModel.DataAnnotations;

namespace ERP_Management_WebAPI.Models
{
    public class MPRByProjectModel
    {
        public int MPR_ID { get; set; }

        // Thêm dấu ? vào tất cả các trường có khả năng NULL trong DB
        public string? MPR_No { get; set; }
        public string? Project_Name { get; set; }
        public string? Project_Code { get; set; }
        public string? Department { get; set; }
        public string? Requestor { get; set; }

        // Nếu Rev trong SQL có thể Null, hãy để int?
        public int? Rev { get; set; }

        public DateTime? Required_Date { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; } // Thêm ? ở đây
        public DateTime? Created_Date { get; set; }
        public string? Created_By { get; set; }
    }
}
