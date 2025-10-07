using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SRPFIQ_ApplicationCore.Entites
{
    [Description("Table qui permet de définir la liste des ressources disponibles pour les mamans.")]
    [Index(nameof(BusNearby))]
    public class Resources : BaseEntity
    {
        [MaxLength(200)]
        [Description("Nom de la resource.")]
        public string Name { get; set; }

        [MaxLength(100)]
        [Description("Numéro de téléphone.")]
        public string PhoneNumber { get; set; }

        [Description("Quartier où est situé l'organisation.")]
        public int IdResourceCity { get; set; }

        [Description("Ville de la resource.")]
        [ForeignKey(nameof(IdResourceCity))]
        public ResourceCities City { get; set; }

        [Description("Addresse de la resource.")]
        public string Address { get; set; }

        [Description("Ligne d'autobus pour s'y rendre.")]
        public string? BusNearby { get; set; }

        [Description("Liste des catégories de la ressource.")]
        public ICollection<ResourceCategories> ResourceCategories { get; set; }

        public ICollection<ResourceBusinessHours> BusinessHours { get; set; } = new List<ResourceBusinessHours>();
    }
}
