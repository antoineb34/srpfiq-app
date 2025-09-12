using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SRPFIQ_MVC.Models.Users
{
    public class UserCreateViewModel
    {
        [Display(Name = "Prénom", Prompt = "Sarah")]
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le prénom ne doit pas dépasser {1} caractères.")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Nom", Prompt = "Masse")]
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser {1} caractères.")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Adresse e-mail", Prompt = "sarah.masse@exemple.com")]
        [Required(ErrorMessage = "L’adresse e-mail est obligatoire.")]
        [StringLength(255, ErrorMessage = "L’adresse e-mail ne doit pas dépasser {1} caractères.")]
        [EmailAddress(ErrorMessage = "L’adresse e-mail n’est pas valide.")]
        [DataType(DataType.EmailAddress)]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Mot de passe")]
        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Le mot de passe doit contenir au moins {2} caractères.")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Rôles")]
        [Required(ErrorMessage = "Sélectionne au moins un rôle.")]
        public List<int> UserRoleIds { get; set; } = [];
        public IEnumerable<SelectListItem> Roles { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
