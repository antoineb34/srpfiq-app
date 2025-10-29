namespace SRPFIQ_MVC.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public bool Active { get; set; }
        public bool MustChangePassword { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public List<UserRolesDTO> UserRoles { get; set; } = new List<UserRolesDTO>();
    }
}