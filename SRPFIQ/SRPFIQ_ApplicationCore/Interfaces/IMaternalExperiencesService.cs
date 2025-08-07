using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IMaternalExperiencesService
    {
        Task<IEnumerable<MaternalExperiencesDTO>> GetAllByIdRequestAsync(int idRrequest);
        Task<MaternalExperiencesDTO?> GetByIdAsync(int id);
        Task<MaternalExperiencesDTO> CreateAsync(MaternalExperiencesDTO maternalExperiences);
        Task<bool> UpdateAsync(int id, MaternalExperiencesDTO maternalExperiences);
        Task<bool> DeleteAsync(int id);
    }
}
