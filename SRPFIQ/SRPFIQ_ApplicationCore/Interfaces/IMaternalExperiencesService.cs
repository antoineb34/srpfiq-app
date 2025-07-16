using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces.maternalExperiences
{
    public interface IMaternalExperiencesService
    {
        Task<IEnumerable<MaternalExperiencesDTO>> GetAllAsync();
        Task<MaternalExperiencesDTO?> GetByIdAsync(int id);
        Task<MaternalExperiencesDTO> CreateAsync(MaternalExperiencesDTO maternalExperiences);
        Task<bool> UpdateAsync(int id, MaternalExperiencesDTO maternalExperiences);
        Task<bool> DeleteAsync(int id);
    }
}
