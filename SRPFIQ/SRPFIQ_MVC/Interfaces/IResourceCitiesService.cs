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
    }
}
