using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IAuthService
    {
        Task<UserLoginResponseViewModel?> LoginAsync(UserLoginViewModel model);
    }
}
