using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO
{
    public class MaternalExperiencesThemesDTO
    {
        public int ID { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsPrenatal { get; set; }

        public ICollection<MaternalExperiences> MaternalExperiences { get; set; }
    }
}
