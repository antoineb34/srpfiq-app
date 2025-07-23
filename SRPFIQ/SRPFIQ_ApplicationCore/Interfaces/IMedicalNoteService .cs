using SRPFIQ_ApplicationCore.DTO.MedicalNotes;

namespace SRPFIQ_ApplicationCore.Interfaces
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
