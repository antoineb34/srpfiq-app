namespace SRPFIQ_MVC.Models.Users
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public bool Active { get; set; }
        public bool MustChangePassword { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public List<UserRoleViewModel> UserRoles { get; set; } = new();
    }
}