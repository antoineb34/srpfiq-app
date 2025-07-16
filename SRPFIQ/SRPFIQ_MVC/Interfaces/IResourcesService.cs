using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IResourcesService
    {
        Task<PaginatedViewModel<ResourceViewModel>> GetAllAsync(int start = 0, int limit = 10);
        Task<ResourceViewModel?> GetByIdAsync(int id);
        Task<ResourceViewModel> CreateAsync(ResourceViewModel resource);
        Task<ResourceViewModel> UpdateAsync(int id, ResourceViewModel resource);
        Task DeleteAsync(int id);
    }
}
