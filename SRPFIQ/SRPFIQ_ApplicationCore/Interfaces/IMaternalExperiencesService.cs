using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;

namespace SRPFIQ_ApplicationCore.Interfaces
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
