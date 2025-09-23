using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCategories;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourceCategoriesService
    {
        Task<List<ResourceCategoriesDTO>> GetAllAsync();
        Task<ResourceCategoriesDTO?> GetByIdAsync(int id);
        Task<ResourceCategoriesDTO> CreateAsync(CreateResourceCategoriesDTO dto);
        Task<bool> DeactivateAsync(int id);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}