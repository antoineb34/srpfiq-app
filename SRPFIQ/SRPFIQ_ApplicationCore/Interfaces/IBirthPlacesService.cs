using SRPFIQ_ApplicationCore.DTO.BirthPlacesDTO;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IBirthPlacesService
    {
        Task<IEnumerable<BirthPlacesDTO>> GetAllAsync();
        Task<BirthPlacesDTO?> GetByIdAsync(int id);
        Task<BirthPlacesDTO> CreateAsync(BirthPlacesDTO birthPlaces);
        Task<bool> UpdateAsync(int id, BirthPlacesDTO birthPlaces);
        Task<bool> DeleteAsync(int id);
    }
}
