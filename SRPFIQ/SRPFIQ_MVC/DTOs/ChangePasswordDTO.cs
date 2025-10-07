namespace SRPFIQ_MVC.DTOs
{
    public sealed class ChangePasswordRequestDTO
    {
        public string ResetToken { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }
}
