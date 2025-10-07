namespace SRPFIQ_MVC.DTOs
{
    public class UpdateUserDTO
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public bool IsActive { get; set; }
        public List<int> UserRoleIds { get; set; } = [];
        public bool MustChangePassword { get; set; }

    }
}
