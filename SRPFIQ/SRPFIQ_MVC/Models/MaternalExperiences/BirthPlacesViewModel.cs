using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.MaternalExperiences
{
    public class BirthPlacesViewModel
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
