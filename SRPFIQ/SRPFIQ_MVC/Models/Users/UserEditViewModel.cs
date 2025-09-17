using Microsoft.AspNetCore.Mvc.Rendering;

namespace SRPFIQ_MVC.Models.Users
{
    public class UserEditViewModel
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public bool IsActive { get; set; }
        public bool MustChangePassword { get; set; }
        public List<int> UserRoleIds { get; set; } = [];
        public IEnumerable<SelectListItem> Roles { get; set; } = [];
    }
}
