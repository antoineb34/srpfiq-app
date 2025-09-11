using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_MVC.Models.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Interfaces.Requests
{
    public interface IRequestService
    {
        Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(string mode, string sortBy, string sortDirection, string id, int start = 0, int limit = 10);
        Task<PaginatedViewModel<RequestViewModel>> GetSearchAsync(IFormCollection form, string mode, string sortBy, string sortDirection, int start = 0, int limit = 10);
        Task<RequestViewModel?> GetByIdAsync(int id);
        Task<RequestViewModel> CreateAsync(RequestViewModel request);
        Task<RequestViewModel> UpdateAsync(int id, RequestViewModel request);
        Task DeleteAsync(int id);
        Task<RequestViewModel> CloseRequestAsync(int id, RequestViewModel request);
    }
}
