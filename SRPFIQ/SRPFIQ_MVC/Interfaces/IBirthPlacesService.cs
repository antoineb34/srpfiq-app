using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IBirthPlacesService
    {
        Task<List<BirthPlacesViewModel>> GetBirthPlacesAsync();
        Task<BirthPlacesViewModel?> GetBirthPlacesByIdAsync(int id);
        Task<BirthPlacesViewModel> CreateBirthPlacesAsync(BirthPlacesViewModel birthPlaces);
        Task<BirthPlacesViewModel> UpdateBirthPlacesAsync(int id, BirthPlacesViewModel birthPlaces);
        Task DeleteBirthPlacesAsync(int id);
    }
}
