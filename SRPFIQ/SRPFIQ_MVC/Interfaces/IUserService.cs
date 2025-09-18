using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllAsync();
        Task<UserDTO> GetById(int id);
        Task<List<UserViewModel>> GetActualAssignedUsersAsync(string requeststatus);
        Task<UserViewModel> CreateAsync(UserCreateViewModel user);
        Task<IEnumerable<UserRolesDTO>> GetRolesAsync();
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
        Task<UserViewModel> UpdateAsync(int id, UserEditViewModel user);
    }
}