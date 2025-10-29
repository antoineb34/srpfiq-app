using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_ApplicationCore.Interfaces
{
        public interface IUserService
        {
                Task<IEnumerable<UserDTO>> GetAllAsync(CancellationToken ct);
                Task<IEnumerable<UserDTO>> GetAllAsync(bool? active, CancellationToken ct);
                Task<List<UserDTO>> GetAllAssignedAsync(string requestStatus);
                Task<UserDTO?> GetByIdAsync(int id);
                Task<UserDTO?> CreateAsync(UserCreateDTO dto, CancellationToken ct);
                Task<UserDTO> UpdateAsync(int id, UserUpdateDTO dto);
                Task<bool> DeactivateAsync(int id);
                Task<bool> ActivateAsync(int id);
                Task<string?> ReinitialiserMotDePasseAsync(int id);
                Task<IEnumerable<UserRolesDTO>> GetUserRoles();
                Task<string> ChangePasswordAsync(string resetToken, string newPassword);
                Task<bool> GetByCourrielAsync(string courriel);
    }
}