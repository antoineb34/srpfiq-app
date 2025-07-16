namespace SRPFIQ_MVC.Models.Users
{
    public class UserLoginResponseViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}
