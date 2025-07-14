namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserChangePasswordDTO
    {
        public int UserId { get; set; }

        public string NewPassword { get; set; } = null!;
    }
}
