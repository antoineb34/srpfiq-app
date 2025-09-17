using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Requests;

namespace SRPFIQ_MVC.Interfaces.Requests
{
    public interface IRequestNoteService
    {
        Task<PaginatedViewModel<RequestNoteViewModel>> GetAllAsync(int idRequest, List<string> roles, int start = 0, int limit = 10);
        Task<int> GetNotesCountAsync(int idRequest, List<string> roles);
        Task<RequestNoteViewModel?> GetByIdAsync(int id);
        Task<RequestNoteViewModel> CreateAsync(RequestNoteViewModel note);
        Task<RequestNoteViewModel> UpdateAsync(int id, RequestNoteViewModel note);
        Task DeleteAsync(int id);
    }
}
