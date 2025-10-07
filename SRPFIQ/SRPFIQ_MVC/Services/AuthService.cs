using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Services
{
    public class AuthService(IApiClientService apiClient, ITokenStoreService tokens) : IAuthService
    {
        private readonly IApiClientService _apiClient = apiClient;
        private readonly ITokenStoreService _tokens = tokens;

        public async Task<UserLoginResponseDTO?> LoginAsync(UserLoginViewModel model)
        {
            var dto = await _apiClient.PostAsync<UserLoginViewModel, UserLoginResponseDTO>(
                "api/Auth/login", model);

            if (dto is null) return null;

            if (dto.RequiresPasswordReset)
            {
                if (!string.IsNullOrWhiteSpace(dto.ResetToken))
                {
                    var ttl = dto.ResetTokenExpiresIn is > 0
                        ? TimeSpan.FromSeconds(dto.ResetTokenExpiresIn!.Value)
                        : TimeSpan.FromMinutes(10);

                    _tokens.SaveRefreshToken(dto.ResetToken!, ttl);
                }
                return dto;
            }

            if (!string.IsNullOrWhiteSpace(dto.Token))
            {
                var ttl = dto.ExpiresIn is > 0
                    ? TimeSpan.FromSeconds(dto.ExpiresIn!.Value)
                    : (TimeSpan?)null;

                _tokens.SaveAccessToken(dto.Token!, ttl);
            }

            return dto;
        }
    }
}
