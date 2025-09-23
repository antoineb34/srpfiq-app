using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourceCitiesService
    {
        Task<List<ResourceCitiesDTO>> GetAllAsync();
        Task<ResourceCitiesDTO> CreateAsync(ResourceCitiesDTO dto);
    }
}
