using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public class CreateUserDTO
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<int> UserRoleIds { get; set; } = [];
    }
}
