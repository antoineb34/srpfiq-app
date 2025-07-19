using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Services
{
    public class AuthService(IApiClientService apiClient) : IAuthService
    {
        private readonly IApiClientService _apiClient = apiClient;

        public async Task<UserLoginResponseViewModel?> LoginAsync(UserLoginViewModel model)
        {
            Console.WriteLine($"AuthService: Calling API with username: {model.UserName}");
            
            try
            {
                var result = await _apiClient
                    .PostAsync<UserLoginViewModel, UserLoginResponseViewModel>(
                        "api/Auth/login",
                        model
                    );
                
                Console.WriteLine($"AuthService: API call successful, token: {result?.Token != null}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AuthService: API call failed: {ex.Message}");
                Console.WriteLine($"AuthService: Exception details: {ex}");
                throw;
            }
        }
    }
}
