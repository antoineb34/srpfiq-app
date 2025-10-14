namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public sealed class ChangePasswordRequestDTO
    {
        public string ResetToken { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }
}
