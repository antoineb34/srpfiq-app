namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserLoginResponseDTO
    {
        public string Token { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
    }
}
