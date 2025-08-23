using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IAuthService
    {
        Task<UserLoginResponseDTO?> LoginAsync(UserLoginRequestDTO loginDto);
    }
}
