using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserRolesDTO
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public bool Active { get; set; } = true;
        public List<User> User { get; set; }
    }
}
