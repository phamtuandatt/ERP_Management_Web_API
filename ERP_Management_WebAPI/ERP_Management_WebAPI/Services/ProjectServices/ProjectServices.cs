using ERP_Management_WebAPI.Data;
using ERP_Management_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP_Management_WebAPI.Services.ProjectServices
{
    public class ProjectServices : IProjectServices
    {
        private readonly ApplicationDbContext _context;

        public ProjectServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectInfo>> GetAllProjectAsync()
        {
            return await _context.ProjectInfos.ToListAsync();
        }

        // Hướng dẫn gọi Stored Procedure chuyên nghiệp
        public async Task<IEnumerable<ProjectInfo>> GetExpensiveProductsAsync(decimal minPrice)
        {
            // Sử dụng FromSqlRaw để gọi Procedure từ SQL
            return await _context.ProjectInfos
                //.FromSqlRaw("EXEC sp_GetExpensiveProducts @MinPrice = {0}", minPrice)
                .FromSqlRaw("SELECT *FROM ProjectInfo")
                .ToListAsync();
        }

        public async Task<IEnumerable<MPRByProjectModel>> GetMPRByProject(string projectCode)
        {
            return await _context.MPRByProjectModels
                    .FromSqlRaw("EXEC sp_GetMPRByProjectCode {0}", projectCode)
                    .ToListAsync();
        }

        public async Task<IEnumerable<POByProjectModel>> GetPOByProjects(string projectName)
        {
            // Sử dụng FromSqlRaw để gọi Procedure từ SQL
            return await _context.POByProjectModels
                .FromSqlRaw("EXEC sp_GetPOByProjectCode {0}", projectName)
                .ToListAsync();
        }
    }
}
