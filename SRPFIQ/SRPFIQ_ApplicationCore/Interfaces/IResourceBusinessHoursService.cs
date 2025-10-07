using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourceBusinessHoursService
    {
        Task<List<ResourceBusinessHoursDTO>> GetAllByResourceAsync(int idResource);
        Task<ResourceBusinessHoursDTO> CreateAsync(ResourceBusinessHoursDTO dto);
        Task<bool> UpdateAsync(int id, ResourceBusinessHoursDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
