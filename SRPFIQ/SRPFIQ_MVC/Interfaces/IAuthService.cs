using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IAuthService
    {
        Task<UserLoginResponseDTO?> LoginAsync(UserLoginViewModel model);
    }
}
