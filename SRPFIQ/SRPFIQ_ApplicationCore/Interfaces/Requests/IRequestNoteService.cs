using SRPFIQ_ApplicationCore.DTO.CreateRequestNote;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.RequestNote;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.UpdateRequestNote;

namespace SRPFIQ_ApplicationCore.Interfaces.Requests
{
    public interface IRequestNoteService
    {
        Task<PaginatedResponse<RequestNoteDTO>> GetAllAsync(int idRequest, List<string> roles, int start = 0, int limit = 10);
        Task<int> GetCountAsync(int idRequest, List<string> roles);
        Task<RequestNoteDTO?> GetByIdAsync(int id);
        Task<RequestNoteDTO> CreateAsync(CreateRequestNoteDTO dto);
        Task<bool> UpdateAsync(int id, UpdateRequestNoteDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
