using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserRolesDTO
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public bool Active { get; set; } = true;
        public ICollection<User> User { get; set; }
    }
}
