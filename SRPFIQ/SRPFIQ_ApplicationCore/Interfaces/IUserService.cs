using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetAllAsync();
        Task<UserDTO?> GetByIdAsync(int id);
        Task<UserDTO> CreateAsync(UserCreateDTO dto);
        Task<UserDTO> UpdateAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<UserRolesDTO>> GetUserRoles();
    }
}
