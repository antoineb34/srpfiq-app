using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IMaternalExperiencesThemesService
    {
        Task<IEnumerable<MaternalExperiencesThemesDTO>> GetAllAsync();
        Task<IEnumerable<MaternalExperiencesThemesDTO>> GetPreNatalAsync();
        Task<IEnumerable<MaternalExperiencesThemesDTO>> GetPostNatalAsync();
        Task<MaternalExperiencesThemesDTO?> GetByIdAsync(int id);
        Task<MaternalExperiencesThemes?> GetEntityByIdAsync(int id);
        Task<List<MaternalExperiencesThemesDTO>> GetAllByIdRequestAsync(int idRequest, bool isPreNatal);
        Task<MaternalExperiencesThemesDTO> CreateAsync(MaternalExperiencesThemesDTO MaternalExperiencesThemes);
        Task<bool> UpdateAsync(int id, MaternalExperiencesThemesDTO MaternalExperiencesThemes);
        Task<bool> DeleteAsync(int id);
    }
}
