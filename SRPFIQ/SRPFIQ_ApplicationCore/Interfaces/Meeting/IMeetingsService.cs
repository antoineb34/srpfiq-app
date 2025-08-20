using SRPFIQ_ApplicationCore.DTO.Meeting;
using SRPFIQ_ApplicationCore.DTO.Resources;

namespace SRPFIQ_ApplicationCore.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<IEnumerable<MeetingsDTO>> GetAllAsync();
        Task<MeetingsDTO?> GetByIdAsync(int id);
        Task<MeetingsDTO> CreateAsync(MeetingsDTO dto);
        Task<bool> UpdateAsync(int id, MeetingsDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
