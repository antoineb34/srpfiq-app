using SRPFIQ_ApplicationCore.DTO.MedicalTransferReasonsDTO;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IMedicalTransferReasonsService
    {
        Task<IEnumerable<MedicalTransferReasonsDTO>> GetAllAsync();
        Task<MedicalTransferReasonsDTO?> GetByIdAsync(int id);
        Task<MedicalTransferReasonsDTO> CreateAsync(MedicalTransferReasonsDTO birthPlaces);
        Task<bool> UpdateAsync(int id, MedicalTransferReasonsDTO birthPlaces);
        Task<bool> DeleteAsync(int id);
    }
}
