using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_MVC.Models.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace SRPFIQ_MVC.Interfaces.Requests
{
    public interface IRequestService
    {
        Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(string requestStatus, string sortBy, string sortDirection, string id, List<string> roles, int start = 0, int limit = 10);
        Task<PaginatedViewModel<RequestViewModel>> GetSearchAsync(IFormCollection form, string sortBy, string sortDirection, int start = 0, int limit = 10);
        void ResetSearch();
        Task<RequestViewModel?> GetByIdAsync(int id);
        Task<RequestViewModel> CreateAsync(RequestViewModel request);
        Task<RequestViewModel> UpdateAsync(int id, RequestViewModel request);
        Task DeleteAsync(int id);
        Task<RequestViewModel> ChangeStatusRequestAsync(int id, RequestViewModel request);
    }
}
