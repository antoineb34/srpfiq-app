using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IAuthService
    {
        Task<UserLoginResponseDTO?> LoginAsync(UserLoginDTO loginDto);
    }
}
