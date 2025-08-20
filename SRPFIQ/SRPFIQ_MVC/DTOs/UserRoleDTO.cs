namespace SRPFIQ_MVC.DTOs.Users
{
    public class UserRoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool Active { get; set; }
    }
}