using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IMedicalTransferReasonsService
    {
        Task<List<MedicalTransferReasonsViewModel>> GetMedicalTransferReasonsAsync();
        Task<MedicalTransferReasonsViewModel?> GetMedicalTransferReasonsByIdAsync(int id);
        Task<MedicalTransferReasonsViewModel> CreateMedicalTransferReasonsAsync(MedicalTransferReasonsViewModel medicalTransferReason);
        Task<MedicalTransferReasonsViewModel> UpdateMedicalTransferReasonsAsync(int id, MedicalTransferReasonsViewModel medicalTransferReason);
        Task DeleteMedicalTransferReasonsAsync(int id);
    }
}
