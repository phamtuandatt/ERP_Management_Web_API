using ERP_Management_WebAPI.Services.ProjectServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace ERP_Management_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectServices _projectServices;

        public ProjectController(IProjectServices projectServices)
        {
            _projectServices = projectServices;
        }

        // 1. API Lấy danh sách sản phẩm (Dữ liệu từ SQL)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectServices.GetAllProjectAsync();
            return Ok(JsonConvert.SerializeObject(projects));
        }

        // 2. API Lấy sản phẩm giá cao (Dữ liệu từ Stored Procedure)
        [HttpGet("expensive/{price}")]
        public async Task<IActionResult> GetExpensive(decimal price)
        {
            var project = await _projectServices.GetExpensiveProductsAsync(price);
            return Ok(project);
        }

        [HttpGet("po-by-project/{projectName}")]
        public async Task<IActionResult> GetPOByProject(string projectName)
        {
            var po = await _projectServices.GetPOByProjects(projectName);
            return Ok(po);
        }


        [HttpGet("mpr-by-project/{projectCode}")]
        public async Task<IActionResult> GetMPRByProject(string projectCode)
        {
            var mpr = await _projectServices.GetMPRByProject(projectCode);
            return Ok(mpr);
        }

        // 3. API Xuất dữ liệu ra file Excel
        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportExcel()
        {
            var projects = await _projectServices.GetAllProjectAsync();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Projects");

                // Đổ dữ liệu từ List vào Excel bắt đầu từ ô A1
                worksheet.Cells["A1"].LoadFromCollection(projects, true);

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string fileName = $"Products_{DateTime.Now:yyyyMMdd}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}
