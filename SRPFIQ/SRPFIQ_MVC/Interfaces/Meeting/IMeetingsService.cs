using SRPFIQ_MVC.Models.Meeting;
using SRPFIQ_MVC.Models.Pagination;

namespace SRPFIQ_MVC.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<PaginatedViewModel<MeetingsViewModel>> GetAllAsync(int start = 0, int limit = 10);
        Task<PaginatedViewModel<MeetingsViewModel>> GetAllByIdRequestAsync(int idrequest, int start = 0, int limit = 10);
        Task<MeetingsViewModel?> GetByIdAsync(int id);
        Task<MeetingsViewModel> CreateAsync(MeetingsViewModel meeting);
        Task<MeetingsViewModel> UpdateAsync(int id, MeetingsViewModel meeting);
        Task DeleteAsync(int id);
    }
}
