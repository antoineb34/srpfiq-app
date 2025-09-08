using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserCreateDTO
    {
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(200, ErrorMessage = "Le prénom ne peut pas dépasser 200 caractères.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(200, ErrorMessage = "Le nom ne peut pas dépasser 200 caractères.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Le nom d’utilisateur est obligatoire.")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Le nom d’utilisateur doit contenir entre 3 et 255 caractères.")]
        [RegularExpression("^[A-Za-z0-9._-]+$", ErrorMessage = "Le nom d’utilisateur ne peut contenir que des lettres, chiffres, points, tirets et underscores.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 12, ErrorMessage = "Le mot de passe doit contenir au moins 12 caractères.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
            ErrorMessage = "Le mot de passe doit contenir une majuscule, une minuscule, un chiffre et un caractère spécial.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Au moins un rôle est requis.")]
        [MinLength(1, ErrorMessage = "Vous devez sélectionner au moins un rôle.")]
        public List<int> UserRoleIds { get; set; } = [];
    }
}
