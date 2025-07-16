
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}