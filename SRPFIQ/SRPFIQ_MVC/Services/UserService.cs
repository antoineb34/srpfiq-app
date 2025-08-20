using SRPFIQ_ApplicationCore.DTO.Users;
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
            var apiUsers = await _apiClient.GetAsync<IEnumerable<UserDTO>>(url) 
                          ?? [];
        
            return [.. apiUsers.Select(u => new UserViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                UserName = u.UserName,
                Active = u.Active,
                MustChangePassword = u.MustChangePassword,
                LastLoginDate = u.LastLoginDate,
                Roles = [.. u.UserRoles.Select(r => r.Name)]
            })];
        }

        public async Task<UserViewModel> CreateAsync(UserCreateViewModel user)
        {
            return await _apiClient.PostAsync<UserCreateViewModel, UserViewModel>("api/Users", user);
        }
    }
}
