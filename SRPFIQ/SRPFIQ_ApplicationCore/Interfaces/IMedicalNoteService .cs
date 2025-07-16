using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces.MedicalNotes
{
    public interface IMedicalNotesService
    {
        Task<IEnumerable<MedicalNotesDTO>> GetAllAsync();
        Task<MedicalNotesDTO?> GetByIdAsync(int id);
        Task<MedicalNotesDTO> CreateAsync(MedicalNotesDTO MedicalNotes);
        Task<bool> UpdateAsync(int id, MedicalNotesDTO MedicalNotes);
        Task<bool> DeleteAsync(int id);
    }
}
