namespace SRPFIQ_MVC.Models.Users
{
    public class UserRoleViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool Active { get; set; }
    }
}