using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class UserRole : BaseEntity, IActivatable
    {
        public string Name { get; set; } = "";
        public bool Active { get; set; } = true;
        public ICollection<User> User { get; set; } = [];

    }
}
