using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IResourceCitiesService
    {
        Task<List<ResourceCitiesViewModel>> GetAllAsync();
        Task<ResourceCitiesViewModel> CreateAsync(ResourceCitiesViewModel model);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
