using System.ComponentModel;

namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceCategoriesViewModel
    {
        [Description("ID de la catégorie.")]
        public int ID { get; set; }

        [DisplayName("Nom")]
        [Description("Nom de la catégorie.")]
        public string Name { get; set; }

        [DisplayName("Actif")]
        [Description("Si la catégorie est disponible ou non.")]
        public bool Active { get; set; } = true;

        [DisplayName("Date de création")]
        [Description("Date de création système de la catégorie.")]
        public DateTime CreatedDate { get; set; }

        public List<ResourceViewModel>? Resources { get; set; }
    }
}
