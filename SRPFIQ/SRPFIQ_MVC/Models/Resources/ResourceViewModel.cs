using System.ComponentModel;

namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public int IdResourceCity { get; set; }

        public ResourceCitiesViewModel City { get; set; }
        public string Address { get; set; } = null!;
        public string? BusNearby { get; set; }

        public List<ResourceCategoriesViewModel> ResourceCategories { get; set; } = new();
        //public List<int> ResourceCategoryIds { get; set; } = new();

        public List<ResourceBusinessHoursViewModel> BusinessHours { get; set; } = new();
    }
}
