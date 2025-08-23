using Microsoft.AspNetCore.Mvc.Rendering;

namespace SRPFIQ_MVC.Models.Users
{
    public class UserCreateViewModel
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public List<int> UserRoleIds { get; set; } = [];
        public IEnumerable<SelectListItem> Roles { get; set; } = [];
    }
}
