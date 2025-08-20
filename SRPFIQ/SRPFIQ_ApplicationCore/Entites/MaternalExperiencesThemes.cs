using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class MaternalExperiencesThemes
    {
        [Key]
        public int ID {  get; set; }

        [MaxLength(50)]
        [Description("Référence interne pour le SRPFIQ.")]
        public string Code { get; set; }

        [MaxLength(200)]
        public string Name { get; set; }

        [Description("Abordé en prénatal (Si false, c’est du postnatal)")]
        public bool IsPrenatal { get; set; }

        public ICollection<MaternalExperiences_MaternalExperiencesThemes> MaternalExperiences_MaternalExperiencesThemes { get; set; }



    }
}
