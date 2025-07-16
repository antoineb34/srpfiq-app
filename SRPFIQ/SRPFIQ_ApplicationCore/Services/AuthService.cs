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
            var users = await _userRepo.GetAllAsync(u => u.UserRoles);

            var user = users.FirstOrDefault(u =>
                u.UserName == loginDto.UserName &&
                u.PasswordHash == loginDto.Password);

            if (user == null)
                return null;

            var token = _jwtService.GenerateToken(user);
            var expiresInSeconds = 3600;

            var responseDto = new UserLoginResponseDTO
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiresInSeconds,
                UserId = user.Id.ToString(),
                Username = user.UserName,
                Roles = user.UserRoles?.Select(r => r.Name).ToList()
            };

            return responseDto;
        }
    }
}
