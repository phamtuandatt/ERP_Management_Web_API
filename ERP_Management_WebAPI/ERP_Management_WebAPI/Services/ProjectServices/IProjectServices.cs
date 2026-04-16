using ERP_Management_WebAPI.Models;

namespace ERP_Management_WebAPI.Services.ProjectServices
{
    public interface IProjectServices
    {
        Task<IEnumerable<ProjectInfo>> GetAllProjectAsync();
        Task<IEnumerable<ProjectInfo>> GetExpensiveProductsAsync(decimal minPrice);

        Task<IEnumerable<POByProjectModel>> GetPOByProjects(string projectName);
        Task<IEnumerable<MPRByProjectModel>> GetMPRByProject(string projectCode);
    }
}
