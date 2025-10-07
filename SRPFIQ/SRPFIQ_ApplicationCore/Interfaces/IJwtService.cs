
using System.Security.Claims;
using SRPFIQ_ApplicationCore.DTO.Auth;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IJwtService
    {
        TokenResult GenerateAccessToken(User user);
        TokenResult GeneratePasswordResetToken(User user);
        bool TryValidatePasswordResetToken(string token, out int userId);
    }
}