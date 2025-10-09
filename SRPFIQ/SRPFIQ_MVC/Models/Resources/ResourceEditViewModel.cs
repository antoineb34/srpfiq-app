namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public int IdResourceCity { get; set; }
        public string Address { get; set; }
        public string? BusNearby { get; set; }
        public string BusinessHoursJson { get; set; } = "[]";
        public List<ResourceBusinessHoursViewModel> BusinessHours { get; set; } = new();
        public List<int>? ResourceCategoryIds { get; set; }
    }

}
