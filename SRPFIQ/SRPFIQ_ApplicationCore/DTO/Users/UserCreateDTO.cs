namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserCreateDTO
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;

        public bool Active { get; set; }

        public bool MustChangePassword { get; set; }

        public List<int> UserRoleIds { get; set; } = new();
    }
}
