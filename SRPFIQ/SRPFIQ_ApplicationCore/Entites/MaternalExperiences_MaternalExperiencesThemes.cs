using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class MaternalExperiences_MaternalExperiencesThemes : BaseEntity
    {
        public int IdMaternalExperiences { get; set; }
        public int IdMaternalExperiencesThemes { get; set; }

        public MaternalExperiences MaternalExperience { get; set; }
        public MaternalExperiencesThemes MaternalExperiencesThemes { get; set; }
    }
}
