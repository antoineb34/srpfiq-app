using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IResourcesService
    {
        Task<List<ResourceViewModel>> GetAllResourcesAsync();
        Task<ResourceViewModel?> GetResourceByIdAsync(int id);
        Task<ResourceViewModel> CreateResourceAsync(ResourceViewModel resource);
        Task<ResourceViewModel> UpdateResourceAsync(int id, ResourceViewModel resource);
        Task DeleteResourceAsync(int id);
    }
}
