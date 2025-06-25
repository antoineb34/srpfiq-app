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
    public class BirthPlaces
    {
        [Key]
        public int ID {  get; set; }

        [MaxLength(100)]
        [Description("Nom de l’établissement.")]
        public string Name { get; set; }

        [Description("Si est disponible pour sélection.")]
        public bool Active { get; set; }
    }
}
