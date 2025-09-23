namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public sealed class ChangePasswordRequestDTO
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
