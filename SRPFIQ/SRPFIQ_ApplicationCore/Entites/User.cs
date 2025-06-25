using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string FirstName { get; set; }

        [MaxLength(200)]
        public string LastName { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string UserName { get; set; }

        public string PasswordHash { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public bool MustChangePassword { get; set; } = true;

        public bool Active { get; set; } = true;
        public ICollection<UserRoles> UserRoles { get; set; }
        public ICollection<Request> Request { get; set; }

    }
}
