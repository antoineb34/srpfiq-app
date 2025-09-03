using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class UserRoles : BaseEntity, IActivatable
    {
        public string Name { get; set; }

        public bool Active { get; set; } = true;
        public ICollection<User> User { get; set; }

    }
}
