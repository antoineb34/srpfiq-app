namespace SRPFIQ_MVC.DTOs
{

    public sealed class UserLoginResponseDTO
    {
        // Branch 1: force reset
        public bool RequiresPasswordReset { get; set; }
        public string? ResetToken { get; set; }
        public int? ResetTokenExpiresIn { get; set; }

        // Branch 2: normal token
        public string? Token { get; set; }
        public string? TokenType { get; set; }
        public int? ExpiresIn { get; set; }
    }
}