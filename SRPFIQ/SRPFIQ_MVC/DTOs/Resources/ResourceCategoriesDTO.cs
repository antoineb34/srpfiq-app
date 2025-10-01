using SRPFIQ_MVC.DTOs.Resources;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SRPFIQ_MVC.DTOs.Resources
{
    public class ResourceCategoriesDTO
    {
        [Description("ID de la catégorie.")]
        public int ID { get; set; }

        [Description("Nom de la catégorie.")]
        public string Name { get; set; }

        [Description("Si la catégorie est disponible ou non.")]
        public bool Active { get; set; }

        [Description("Date de création système de la catégorie.")]
        public DateTime CreatedDate { get; set; }

        [JsonIgnore]
        public List<ResourcesDTO> Resources { get; set; }
    }
}
