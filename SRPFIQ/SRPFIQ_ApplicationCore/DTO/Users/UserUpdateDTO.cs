using System.ComponentModel.DataAnnotations;

public class UserUpdateDTO
{
    [MaxLength(200)]
    public string? FirstName { get; set; }
    [MaxLength(200)]
    public string? LastName { get; set; }

    [EmailAddress, MaxLength(255)]
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public List<int>? UserRoleIds { get; set; }
    public bool? MustChangePassword { get; set; }
    public bool? Active { get; set; }
}