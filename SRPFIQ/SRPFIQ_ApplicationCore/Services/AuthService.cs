using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class AuthService(IRepositoryCRUD<User> userRepo, IJwtService jwtService) : IAuthService
    {
        private readonly IRepositoryCRUD<User> _userRepo = userRepo;
        private readonly IJwtService _jwtService = jwtService;

        public async Task<UserLoginResponseDTO?> LoginAsync(UserLoginRequestDTO loginDto)
        {
            var user = await _userRepo
                .GetByCondition(u => u.Active && u.UserName == loginDto.UserName, u => u.UserRoles)
                .FirstOrDefaultAsync();

            if (user is null) return null;

            var hasher = new PasswordHasher<User>();
            var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
            if (verify == PasswordVerificationResult.Failed) return null;

            if (user.MustChangePassword)
            {
                var reset = _jwtService.GeneratePasswordResetToken(user);
                return new UserLoginResponseDTO
                {
                    RequiresPasswordReset = true,
                    ResetToken = reset.Token,
                    ResetTokenExpiresIn = reset.ExpiresInSeconds
                };
            }

            user.LastLoginDate = DateTime.UtcNow;
            await _userRepo.SaveChangesAsync();

            var access = _jwtService.GenerateAccessToken(user);
            return new UserLoginResponseDTO
            {
                RequiresPasswordReset = false,
                Token = access.Token,
                TokenType = "Bearer",
                ExpiresIn = access.ExpiresInSeconds
            };
        }

    }
}
