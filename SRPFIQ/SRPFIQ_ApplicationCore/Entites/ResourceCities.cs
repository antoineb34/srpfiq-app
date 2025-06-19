using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.Entites
{
    [Description("Table qui permet de définir les quartiers disponibles lors de la création/recherche d’une ressource.")]
    [Index(nameof(Name), IsUnique = true)]
    public class ResourceCities
    {
        [Key]
        [Description("ID du quartier.")]
        public int ID { get; set; }

        [Description("Nom du quartier.")]
        public string Name { get; set; }

        [Description("Si le quartier est disponible ou non.")]
        [DefaultValue(true)]
        public bool Active { get; set; }

        [Description("Date de la création système du quartier.")]
        public DateTime CreatedDate { get; set; }

        [Description("Liste de resources de la ville.")]
        public ICollection<Resources> Resources { get; set; }
    }
}
