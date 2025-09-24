using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.Users
{
    public class UserChangePasswordViewModel
    {
        [Display(Name = "Mot de passe actuel")]
        [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Nouveau mot de passe")]
        [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins {2} caractères.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$",
            ErrorMessage = "Le mot de passe doit contenir au moins une majuscule, une minuscule, un chiffre et un caractère spécial.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Confirmer le nouveau mot de passe")]
        [Required(ErrorMessage = "La confirmation du mot de passe est obligatoire.")]
        [Compare("NewPassword", ErrorMessage = "La confirmation ne correspond pas au nouveau mot de passe.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
