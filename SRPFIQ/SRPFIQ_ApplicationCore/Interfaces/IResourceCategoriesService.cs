using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourceCategoriesService
    {
        Task<List<ResourceCategoriesDTO>> GetAllAsync();
        Task<ResourceCategoriesDTO> CreateAsync(ResourceCategoriesDTO dto);
    }
}
