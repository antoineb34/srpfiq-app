using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;
using System.Text.Json;

namespace SRPFIQ_MVC.Services
{
    public class UserService(IApiClientService apiClient, ITokenStoreService tokens) : IUserService
    {
        private readonly IApiClientService _apiClient = apiClient;
        private readonly ITokenStoreService _tokens = tokens;

        public bool HasResetToken() => !string.IsNullOrWhiteSpace(_tokens.GetRefreshToken());

        public async Task<IEnumerable<UserViewModel>> GetAllAsync(bool? active = null)
        {
            var endpoint = active.HasValue
                ? $"api/Users?active={(active.Value ? "true" : "false")}"
                : "api/Users";

            var apiUsers = await _apiClient.GetAsync<IEnumerable<UserDTO>>(endpoint) ?? [];

            return apiUsers.Select(u => new UserViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                UserName = u.UserName,
                Active = u.Active,
                MustChangePassword = u.MustChangePassword,
                LastLoginDate = u.LastLoginDate,
                Roles = [.. (u.UserRoles ?? Enumerable.Empty<UserRolesDTO>())
                        .Where(r => r.Active)
                        .Select(r => r.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(n => n)]
            });
        }

        public async Task<UserViewModel> CreateAsync(UserCreateViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.FirstName) ||
                string.IsNullOrWhiteSpace(vm.LastName) ||
                string.IsNullOrWhiteSpace(vm.UserName) ||
                string.IsNullOrWhiteSpace(vm.Password) ||
                vm.UserRoleIds is null || vm.UserRoleIds.Count == 0)
            {
                throw new ArgumentException("All fields required and at least one role.");
            }

            var req = new CreateUserDTO
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                UserName = vm.UserName,
                Password = vm.Password,
                UserRoleIds = vm.UserRoleIds
            };

            var created = await _apiClient.PostAsync<CreateUserDTO, UserResponseDTO>("api/Users", req)
                          ?? throw new InvalidOperationException("Empty response.");

            return new UserViewModel
            {
                Id = created.Id,
                FirstName = created.FirstName,
                LastName = created.LastName,
                UserName = created.UserName,
                Active = created.Active,
                MustChangePassword = created.MustChangePassword,
                LastLoginDate = created.LastLoginDate,
                Roles = [.. created.Roles
                    .Select(r => r.Name)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct()]

            };
        }

        public async Task<IEnumerable<UserRolesDTO>> GetRolesAsync()
        {
            return await _apiClient.GetAsync<IEnumerable<UserRolesDTO>>("api/Users/roles") ?? [];
        }

        public async Task<List<UserViewModel>> GetActualAssignedUsersAsync(string requestStatus)
        {
            var result = await _apiClient.GetAsync<List<UserViewModel>>($"api/Users/Assigned/{requestStatus}");
            return result ?? [];
        }

        public async Task<bool> ActivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/Users/{id}/activate", new { });

        public async Task<bool> DeactivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/Users/{id}/deactivate", new { });

        public async Task<string?> ReinitialiserMotDePasse(int id)
        {
            var result = await _apiClient.PatchAsync<object, Dictionary<string, string>>(
                $"api/Users/{id}/reinitialiser", new { });
            return result?["motDePasse"];
        }

        public async Task<UserDTO> GetById(int id)
        {
            var user = await _apiClient.GetAsync<UserDTO>($"api/Users/{id}") ?? throw new KeyNotFoundException($"User with id {id} was not found.");
            return user;
        }

        public async Task<bool> GetByCourrielAsync(string courriel)
        {
            var user = await _apiClient.GetAsync<bool>($"api/Users/exist/{courriel}");
            return user;
        }

        public async Task<UserViewModel> UpdateAsync(int id, UserEditViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.FirstName) ||
                string.IsNullOrWhiteSpace(vm.LastName) ||
                string.IsNullOrWhiteSpace(vm.UserName) ||
                vm.UserRoleIds is null || vm.UserRoleIds.Count == 0)
            {
                throw new ArgumentException("All required fields must be filled and at least one role assigned.");
            }

            var req = new UpdateUserDTO
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                UserName = vm.UserName,
                UserRoleIds = vm.UserRoleIds,
                IsActive = vm.IsActive,
                MustChangePassword = vm.MustChangePassword
            };

            var updated = await _apiClient.PutAsync<UpdateUserDTO, UserResponseDTO>($"api/Users/{id}", req)
                          ?? throw new InvalidOperationException("Empty response from API when updating user.");

            return new UserViewModel
            {
                Id = updated.Id,
                FirstName = updated.FirstName,
                LastName = updated.LastName,
                UserName = updated.UserName,
                Active = updated.Active,
                MustChangePassword = updated.MustChangePassword,
                LastLoginDate = updated.LastLoginDate,
                Roles = [.. (updated.Roles ?? Enumerable.Empty<UserRolesDTO>())
                    .Where(r => r.Active)
                    .Select(r => r.Name)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(n => n)]
            };
        }

        public async Task<string> ChangePasswordAsync(string newPassword)
        {
            var token = _tokens.GetRefreshToken();
            if (string.IsNullOrWhiteSpace(token)) return "invalid_reset_token";

            var payload = new ChangePasswordRequestDTO { ResetToken = token, NewPassword = newPassword };

            var result = await _apiClient.PatchAsync<ChangePasswordRequestDTO, JsonElement>(
                "api/Users/change-password", payload);

            // Si la réponse est vide (NoContent), c'est un succès
            if (result.ValueKind == JsonValueKind.Undefined)
            {
                _tokens.Clear();
                return "success";
            }

            // Extraire le "code" du JSON
            if (result.TryGetProperty("code", out var codeElement))
            {
                var code = codeElement.GetString();
                if (code == "success")
                    _tokens.Clear();
                return code ?? "unexpected_error";
            }

            return "unexpected_error";
        }
    }
}
