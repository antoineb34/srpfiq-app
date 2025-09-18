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
            var users = await _userRepo.GetAllAsync(
                q => q.Include(u => u.UserRoles),
                asNoTracking: false
            );

            // Find user by username first (don’t compare password yet)
            var user = users.FirstOrDefault(u => u.UserName == loginDto.UserName);

            if (user == null)
                return null;

            // Verify hashed password
            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;


            user.LastLoginDate = DateTime.Now;
            await _userRepo.SaveChangesAsync();

            // Generate token if password matches
            var token = _jwtService.GenerateToken(user);
            var expiresInSeconds = 3600;

            return new UserLoginResponseDTO
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiresInSeconds
            };
        }
    }
}
