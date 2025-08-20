using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.Interfaces.Requests
{
    public interface IRequestNoteService
    {
        Task<IEnumerable<RequestNoteDTO>> GetAllAsync();
        Task<RequestNoteDTO?> GetByIdAsync(int id);
        Task<RequestNoteDTO> CreateAsync(RequestNoteDTO dto);
        Task<bool> UpdateAsync(int id, RequestNoteDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
