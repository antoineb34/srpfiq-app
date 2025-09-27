using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SRPFIQ_ApplicationCore.DTO.Resources
{
    public class ResourcesDTO
    {
        [Description("ID de la resources.")]
        public int ID { get; set; }

        [Description("Nom de la resource.")]
        public string Name { get; set; }

        [Description("Numéro de téléphone.")]
        public string PhoneNumber { get; set; }

        [Description("Quartier où est situé l'organisation.")]
        public int IdResourceCity { get; set; }

        [Description("Ville de la resource.")]
        public ResourceCitiesDTO? City { get; set; }

        [Description("Addresse de la resource.")]
        public string Address { get; set; }

        [Description("Ligne d'autobus pour s'y rendre.")]
        public string? BusNearby { get; set; }

        [Description("Liste des catégories de la ressource.")]
        public List<ResourceCategoriesDTO> ResourceCategories { get; set; } = new();

        public int? ResourceCategoryIds { get; set; }

        //public List<ResourceCategoriesDTO> ResourceCategories { get; set; }

        public List<ResourceBusinessHoursDTO> BusinessHours { get; set; } = new();
    }
}
