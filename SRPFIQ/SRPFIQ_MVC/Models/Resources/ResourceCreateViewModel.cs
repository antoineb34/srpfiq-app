using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceCreateViewModel
    {
        [Display(Name = "Nom")]
        public string Name { get; set; }

        [Display(Name = "# de téléphone")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Quartiers")]
        public int IdResourceCity { get; set; }
        
        [Display(Name = "Adresse")]
        public string Address { get; set; }
        public string BusNearby { get; set; }
        public string? BusinessHoursJson { get; set; }

        public List<ResourceBusinessHoursViewModel> BusinessHours { get; set; } = new();

        public List<int>? ResourceCategoryIds { get; set; }

    }
}
