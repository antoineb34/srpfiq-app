using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.Interfaces;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.Entites
{
    [Description("Table qui permet de définir des catégories de ressources afin de simplifier la recherche.")]
    [Index(nameof(Name), IsUnique = true)]
    public class ResourceCategories : BaseEntity, IActivatable, IHasCreated
    {
        [Description("Nom de la catégorie.")]
        public string Name { get; set; }

        [Description("Si la catégorie est disponible ou non.")]
        [DefaultValue(true)]
        public bool Active { get; set; }

        [Description("Date de création système de la catégorie.")]
        public DateTime CreatedDate { get; set; }

        public ICollection<Resources> Resources { get; set; }
    }
}
