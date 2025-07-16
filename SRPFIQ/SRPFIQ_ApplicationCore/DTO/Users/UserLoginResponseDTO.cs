namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserLoginResponseDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}
