using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public sealed class UserUpdateDTO
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? Password { get; set; }
        public List<int> UserRoleIds { get; set; } = [];
        public bool Active { get; set; }
        public bool MustChangePassword { get; set; }
    }
}
