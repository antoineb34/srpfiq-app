using Microsoft.Extensions.Primitives;
using SRPFIQ_ApplicationCore.DTO.ChangeStatusRequest;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.Interfaces.Requests
{
    public interface IRequestService
    {
        Task<PaginatedResponse<RequestDTO>> GetAllAsync(string requestStatus, string sortBy, string sortDirection, string id, List<string> roles, int start, int limit);
        Task<PaginatedResponse<RequestDTO>> GetSearchAsync(string sortBy, string sortDirection, int start, int limit, Dictionary<string, string[]> search = null);
        Task<RequestDTO?> GetByIdAsync(int id);
        Task<RequestDTO> CreateAsync(RequestDTO dto);
        Task<bool> UpdateAsync(int id, RequestDTO dto);
        Task<bool> ChangeStatusRequestAsync(int id, ChangeStatusRequestDTO dto);
        Task<bool> IsRequestAssignedToUser(int requestId, int idUser);
    }
}
