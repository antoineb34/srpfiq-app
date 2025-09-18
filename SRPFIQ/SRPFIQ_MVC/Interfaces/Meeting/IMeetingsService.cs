using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_MVC.Models.Meeting;
using SRPFIQ_MVC.Models.Pagination;

namespace SRPFIQ_MVC.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<PaginatedViewModel<MeetingsViewModel>> GetAllAsync(int start = 0, int limit = 10);
        Task<List<MeetingsViewModel>> GetAllByIdRequestAsync(int idrequest, List<string> roles, int start = 0, int limit = 10);
        Task<MeetingsViewModel?> GetByIdAsync(int id);
        Task<RapportTempsViewModel> GetMeetingsByRoleAsync(int idRequete, int role);
        Task<MeetingsViewModel> CreateAsync(MeetingsViewModel meeting);
        Task<MeetingsViewModel> UpdateAsync(int id, MeetingsViewModel meeting);
        Task DeleteAsync(int id);
    }
}
