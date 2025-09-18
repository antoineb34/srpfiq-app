namespace SRPFIQ_MVC.DTOs
{

    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public bool IsActive { get; set; }
        public List<int> RoleIds { get; set; } = [];
    }
}
