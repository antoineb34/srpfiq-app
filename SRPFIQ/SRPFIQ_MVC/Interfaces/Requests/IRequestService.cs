using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_MVC.Models.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Interfaces.Requests
{
    public interface IRequestService
    {
        Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(int start = 0, int limit = 10);
        Task<RequestViewModel?> GetByIdAsync(int id);
        Task<RequestViewModel> CreateAsync(RequestViewModel request);
        Task<RequestViewModel> UpdateAsync(int id, RequestViewModel request);
        Task DeleteAsync(int id);
    }
}
