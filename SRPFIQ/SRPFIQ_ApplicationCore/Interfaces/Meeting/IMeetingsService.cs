namespace SRPFIQ_ApplicationCore.Interfaces.Meeting
{
    public interface IMeetingsService
    {
        Task<IEnumerable<object>> GetAllAsync();
        Task<object?> GetByIdAsync(int id);
        Task<object> CreateAsync(object dto);
        Task<bool> UpdateAsync(int id, object dto);
        Task<bool> DeleteAsync(int id);
    }
}
