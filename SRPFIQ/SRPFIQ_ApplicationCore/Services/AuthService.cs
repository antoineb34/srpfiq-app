using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class AuthService(IRepositoryCRUD<User> userRepo, IMapper mapper) : IAuthService
    {
        private readonly IRepositoryCRUD<User> _userRepo = userRepo;
        private readonly IMapper _mapper = mapper;

        public async Task<UserLoginResponseDTO?> LoginAsync(UserLoginDTO loginDto)
        {
            var users = await _userRepo.GetAllAsync();

            var user = users.FirstOrDefault(u =>
                u.UserName == loginDto.UserName &&
                u.PasswordHash == loginDto.Password);

            if (user == null)
                return null;

            return _mapper.Map<UserLoginResponseDTO>(user);
        }
    }
}
