using SRPFIQ_MVC.DTOs.Resources;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SRPFIQ_MVC.DTOs.Resources
{
    public class ResourceCitiesDTO
    {
        [Description("ID du quartier.")]
        public int ID { get; set; }

        [Description("Nom du quartier.")]
        public string Name { get; set; }

        [Description("Si le quartier est disponible ou non.")]
        public bool Active { get; set; } = true;

        [Description("Date de la création système du quartier.")]
        public DateTime CreatedDate { get; set; }

        [JsonIgnore]
        [Description("Liste de resources de la ville.")]
        public List<ResourcesDTO> Resources { get; set; }
    }
}
