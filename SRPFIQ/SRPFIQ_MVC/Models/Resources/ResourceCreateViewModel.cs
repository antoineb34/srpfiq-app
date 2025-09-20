namespace SRPFIQ_MVC.Models.Resources
{
    public class ResourceCreateViewModel
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public int IdResourceCity { get; set; }
        public string Address { get; set; }
        public string BusNearby { get; set; }

        public List<int> ResourceCategoryIds { get; set; } = new();
    }
}
