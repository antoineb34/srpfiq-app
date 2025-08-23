using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public class CreateUserDTO
    {
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        [MinLength(1, ErrorMessage = "At least one role must be selected.")]
        public List<int> UserRoleIds { get; set; } = new();
    }
}
