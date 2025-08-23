using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllAsync();
        Task<UserViewModel> CreateAsync(UserCreateViewModel user);
        Task<IEnumerable<UserRolesDTO>> GetRolesAsync();
    }
}