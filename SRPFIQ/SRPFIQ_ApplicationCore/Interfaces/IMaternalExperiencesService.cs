using SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.UpdateMaternalExperiencesDTO;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IMaternalExperiencesService
    {
        Task<MaternalExperiencesDTO> GetAllByIdRequestAsync(int idRequest);
        Task<MaternalExperiencesDTO?> GetByIdAsync(int id);
        Task<MaternalExperiencesDTO> CreateAsync(CreateMaternalExperiencesDTO maternalExperiences);
        Task<bool> UpdateAsync(int id, UpdateMaternalExperiencesDTO maternalExperiences);
        Task<bool> DeleteAsync(int id);
    }
}
