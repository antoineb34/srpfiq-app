using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.DTO.Users
{
    public class UserCreateDTO
    {
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Le nom d’utilisateur est obligatoire.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Au moins un rôle est requis.")]
        [MinLength(1, ErrorMessage = "Vous devez sélectionner au moins un rôle.")]
        public List<int> UserRoleIds { get; set; } = [];
    }
}
