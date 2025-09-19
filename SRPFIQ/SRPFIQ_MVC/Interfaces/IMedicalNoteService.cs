using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IMedicalNoteService
    {
        Task<List<MedicalNotesViewModel>> GetAllMedicalNotesByIdRequestAsync(int idRequest);
        Task<MedicalNotesViewModel?> GetMedicalNotesByIdAsync(int id);
        Task<MedicalNotesViewModel> CreateMedicalNotesAsync(MedicalNotesViewModel MedicalNotes);
        Task<MedicalNotesViewModel> UpdateMedicalNotesAsync(int id, MedicalNotesViewModel MedicalNotes);
        Task DeleteMedicalNotesAsync(int id);
    }
}
