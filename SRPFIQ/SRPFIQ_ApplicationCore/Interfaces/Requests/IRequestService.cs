using SRPFIQ_ApplicationCore.DTO.CloseRequest;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.Interfaces.Requests
{
    public interface IRequestService
    {
        Task<PaginatedResponse<RequestDTO>> GetAllAsync(string mode, string sortBy, string sortDirection, string id, int start, int limit);
        Task<PaginatedResponse<RequestDTO>> GetSearchAsync(string mode, string sortBy, string sortDirection, int start, int limit, Dictionary<string, string> search = null);
        Task<RequestDTO?> GetByIdAsync(int id);
        Task<RequestDTO> CreateAsync(RequestDTO dto);
        Task<bool> UpdateAsync(int id, RequestDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> CloseRequestAsync(int id, CloseRequestDTO dto);
    }
}
