using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCities;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourceCitiesService
    {
        Task<List<ResourceCitiesDTO>> GetAllAsync();
        Task<ResourceCitiesDTO?> GetByIdAsync(int id);
        Task<ResourceCitiesDTO> CreateAsync(CreateResourceCitiesDTO dto);
        Task<bool> DeactivateAsync(int id);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}