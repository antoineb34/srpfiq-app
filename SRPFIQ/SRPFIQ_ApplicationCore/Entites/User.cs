using System.ComponentModel.DataAnnotations;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class User : BaseEntity, IActivatable
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime? LastLoginDate { get; set; }
        public bool MustChangePassword { get; set; } = true;
        public bool Active { get; set; } = true;
        public ICollection<UserRole> UserRoles { get; set; } = [];
        public ICollection<Request> Request { get; set; } = [];

    }
}
