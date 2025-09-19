
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateMeetingsDTO;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.UpdateMeetingsDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<IEnumerable<MeetingsDTO>> GetAllAsync();
        Task<IEnumerable<MeetingsDTO>> GetAllByIdRequestAsync(int idRequest, List<string> roles);
        Task<MeetingsStatsDTO> GetAllByIdRequestByRoleAsync(int idRequest, int role);
        Task<MeetingsDTO?> GetByIdAsync(int id);
        Task<MeetingsDTO> CreateAsync(CreateMeetingsDTO dto);
        Task<bool> UpdateAsync(int id, UpdateMeetingsDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
