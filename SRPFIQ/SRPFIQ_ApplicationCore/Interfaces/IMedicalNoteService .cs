using SRPFIQ_ApplicationCore.DTO.MedicalNotes;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesCreate;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesUpdate;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IMedicalNotesService
    {
        Task<IEnumerable<MedicalNotesDTO>> GetAllByIdRequestAsync(int idRequest);
        Task<MedicalNotesDTO?> GetByIdAsync(int id);
        Task<MedicalNotesDTO> CreateAsync(CreateMedicalNotesDTO MedicalNotes);
        Task<bool> UpdateAsync(int id, UpdateMedicalNotesDTO MedicalNotes);
        Task<bool> DeleteAsync(int id);
    }
}
