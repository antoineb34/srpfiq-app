using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceCitiesViewModel
    {
        [Description("ID du quartier.")]
        public int ID { get; set; }
        
        [Required]
        [DisplayName("Nom")]
        [Description("Nom du quartier.")]
        public string Name { get; set; }
        
        [DisplayName("Actif")]
        [Description("Si le quartier est disponible ou non.")]
        public bool Active { get; set; } = true;

        [DisplayName("Date de création")]
        [Description("Date de la création système du quartier.")]
        public DateTime CreatedDate { get; set; }

        [Description("Liste de resources de la ville.")]
        public ICollection<ResourceViewModel>? Resources { get; set; }
    }
}
