using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IMaternalExperiencesService
    {
        Task<MaternalExperiencesViewModel> GetAllMaternalExperiencesByIdRequestAsync(int idRequest);
        Task<MaternalExperiencesViewModel?> GetMaternalExperiencesByIdAsync(int id);
        Task<MaternalExperiencesViewModel> CreateMaternalExperiencesAsync(MaternalExperiencesViewModel maternalExperiences);
        Task<MaternalExperiencesViewModel> UpdateMaternalExperiencesAsync(int id, MaternalExperiencesViewModel maternalExperiences);
        Task DeleteMaternalExperiencesAsync(int id);
    }
}
