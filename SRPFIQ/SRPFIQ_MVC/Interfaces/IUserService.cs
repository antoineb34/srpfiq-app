using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllAsync(bool? active = null);
        Task<UserDTO> GetById(int id);
        Task<List<UserViewModel>> GetActualAssignedUsersAsync(string requeststatus);
        Task<UserViewModel> CreateAsync(UserCreateViewModel user);
        Task<IEnumerable<UserRolesDTO>> GetRolesAsync();
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
        Task<string?> ReinitialiserMotDePasse(int id);
        Task<UserViewModel> UpdateAsync(int id, UserEditViewModel user);
        Task<string> ChangePasswordAsync(string newPassword);
        bool HasResetToken();
        Task<bool> GetByCourrielAsync(string userName);
    }
}