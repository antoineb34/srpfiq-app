using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IResourcesService
    {
        Task<PaginatedViewModel<ResourceViewModel>> GetAllAsync(int start = 0, int limit = 10);
        Task<PaginatedViewModel<ResourceViewModel>> GetSearchAsync(IFormCollection form, int start = 0, int limit = 10);
        void ResetSearch();
        Task<ResourceViewModel?> GetByIdAsync(int id);
        Task<ResourceViewModel> CreateAsync(ResourceCreateViewModel model);
        Task<ResourceViewModel> UpdateAsync(int id, ResourceEditViewModel model);
        Task DeleteAsync(int id);
        Task<List<ResourceCitiesViewModel>> GetAllCitiesAsync();
        Task<List<ResourceCategoriesViewModel>> GetAllCategoriesAsync();
    }
}
