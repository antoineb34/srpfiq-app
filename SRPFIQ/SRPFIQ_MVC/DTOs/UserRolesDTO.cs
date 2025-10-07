namespace SRPFIQ_MVC.DTOs
{
    public class UserRolesDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool Active { get; set; }
    }
}