using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Resources;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourcesService
    {
        Task<ResourcesDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ResourcesDTO>> GetAllAsync();
        Task<ResourcesDTO> CreateAsync(ResourcesDTO dto);
        Task<bool> UpdateAsync(int id, ResourcesDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
