using SRPFIQ_ApplicationCore.DTO;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourcesService
    {
        Task<ResourceDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ResourceDTO>> GetAllAsync();
        Task<ResourceDTO> CreateAsync(ResourceDTO dto);
        Task<bool> UpdateAsync(int id, ResourceDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
