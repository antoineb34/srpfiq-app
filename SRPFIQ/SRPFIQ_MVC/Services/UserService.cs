using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Services
{
    public class UserService(IApiClientService apiClient) : IUserService
    {
        private readonly IApiClientService _apiClient = apiClient;

        public async Task<IEnumerable<UserViewModel>> GetAllAsync()
        {
            var url = "api/Users";

            var users = await _apiClient.GetAsync<IEnumerable<UserViewModel>>(url);

            return users ?? [];
        }

        public async Task<UserViewModel> CreateAsync(UserCreateViewModel user)
        {
            return await _apiClient.PostAsync<UserCreateViewModel, UserViewModel>("api/Users", user);
        }
    }
}
