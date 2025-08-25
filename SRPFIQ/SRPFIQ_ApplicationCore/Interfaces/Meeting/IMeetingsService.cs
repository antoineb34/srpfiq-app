
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<IEnumerable<Meetings>> GetAllAsync();
        Task<IEnumerable<Meetings>> GetAllByIdRequestAsync(int idRequest);
        Task<Meetings?> GetByIdAsync(int id);
        Task<Meetings> CreateAsync(Meetings dto);
        Task<bool> UpdateAsync(int id, Meetings dto);
        Task<bool> DeleteAsync(int id);
    }
}
