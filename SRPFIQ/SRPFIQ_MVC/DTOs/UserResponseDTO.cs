using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_MVC.DTOs
{
    public class UserResponseDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool Active { get; set; }
        public bool MustChangePassword { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public List<UserRolesDTO> Roles { get; set; } = [];
    }
}