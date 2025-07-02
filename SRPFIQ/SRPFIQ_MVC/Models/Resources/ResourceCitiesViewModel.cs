using System.ComponentModel;
using SRPFIQ_ApplicationCore.DTO;

namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceCitiesViewModel
    {
        [Description("ID du quartier.")]
        public int ID { get; set; }

        [Description("Nom du quartier.")]
        public string Name { get; set; }

        [Description("Si le quartier est disponible ou non.")]
        public bool Active { get; set; } = true;

        [Description("Date de la création système du quartier.")]
        public DateTime CreatedDate { get; set; }

        [Description("Liste de resources de la ville.")]
        public ICollection<ResourceDTO> Resources { get; set; }
    }
}
