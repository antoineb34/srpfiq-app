using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IMaternalExperiencesThemesService
    {
        Task<List<MaternalExperiencesThemesViewModel>> GetPreNatalMaternalExperiencesThemesAsync();
        Task<List<MaternalExperiencesThemesViewModel>> GetPostNatalMaternalExperiencesThemesAsync();
        Task<MaternalExperiencesThemesViewModel?> GetMaternalExperiencesThemesByIdAsync(int id);
        Task<List<MaternalExperiencesThemesViewModel>> GetMaternalExperiencesThemesByIdRequestAsync(int idRequest, bool isPreNatal);
        Task<MaternalExperiencesThemesViewModel> CreateMaternalExperiencesThemesAsync(MaternalExperiencesThemesViewModel MaternalExperiencesThemes);
        Task<MaternalExperiencesThemesViewModel> UpdateMaternalExperiencesThemesAsync(int id, MaternalExperiencesThemesViewModel MaternalExperiencesThemes);
        Task DeleteMaternalExperiencesThemesAsync(int id);
    }
}
