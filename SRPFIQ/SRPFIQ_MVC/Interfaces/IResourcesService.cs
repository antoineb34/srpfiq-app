using SRPFIQ_MVC.Models;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IResourcesService
    {
        Task<List<ResourceDto>> GetAllResourcesAsync();
        Task<ResourceDto> GetResourceByIdAsync(int id);
        Task<ResourceDto> CreateResourceAsync(ResourceDto resource);
        Task<ResourceDto> UpdateResourceAsync(int id, ResourceDto resource);
        Task DeleteResourceAsync(int id);
    }
}
