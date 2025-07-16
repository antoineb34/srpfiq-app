using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Services
{
    public class AuthService(IApiClientService apiClient) : IAuthService
    {
        private readonly IApiClientService _apiClient = apiClient;

        public async Task<UserLoginResponseViewModel?> LoginAsync(UserLoginViewModel model)
        {
            return await _apiClient
                .PostAsync<UserLoginViewModel, UserLoginResponseViewModel>(
                    "api/Auth/login",
                    model
                );
        }
    }
}
