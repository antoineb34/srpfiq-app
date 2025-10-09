using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserUpdateDTO
    {
        [Required, StringLength(200)]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(200)]
        public string LastName { get; set; } = null!;

        [Required, StringLength(255)]
        [EmailAddress(ErrorMessage = "Le nom d’utilisateur doit être un courriel valide.")]
        public string UserName { get; set; } = null!;

        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$",
            ErrorMessage = "Le mot de passe doit contenir une majuscule, une minuscule, un chiffre et un caractère spécial.")]
        public string? Password { get; set; }

        [MinLength(1, ErrorMessage = "Vous devez sélectionner au moins un rôle.")]
        public List<int> UserRoleIds { get; set; } = [];

        public bool IsActive { get; set; }

        public bool MustChangePassword { get; set; }
    }
}
