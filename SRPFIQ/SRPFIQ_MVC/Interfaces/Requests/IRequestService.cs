using SRPFIQ_MVC.DTOs.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using static SRPFIQ_MVC.Services.Requests.RequestService;
using System.Security.Claims;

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
        Task<bool> IsRequestAssignedToUser(int id, int idUser);
        Task<AccessCheckCode> RequestAccessManagement(IRequestService request, int idrequest, ClaimsPrincipal user, string action, int? idRedacteur=null);
    }
}
