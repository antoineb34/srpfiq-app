using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.DependencyResolver;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Controllers
{
    public class UsersController(IUserService userService) : Controller
    {
        private readonly IUserService _userService = userService;

        [Authorize(Policy = "SuperMamanRelais")]
        public async Task<IActionResult> Index([FromQuery] bool? active)
        {
            var users = await _userService.GetAllAsync(active);
            return View(users);
        }


        [Authorize(Policy = "SuperMamanRelais")]
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var roles = await _userService.GetRolesAsync();
            var vm = new UserCreateViewModel
            {
                Roles = [.. roles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name })]
            };
            return View(vm);
        }

        [Authorize(Policy = "SuperMamanRelais")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var user = await _userService.GetById(id);
            if (user is null) return NotFound();

            var roles = await _userService.GetRolesAsync();

            var vm = new UserEditViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                IsActive = user.Active,

                UserRoleIds = user.UserRoles?.Select(r => r.Id).ToList() ?? [],

                Roles = roles.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
            };

            return View(vm);
        }

        [Authorize(Policy = "SuperMamanRelais")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserEditViewModel vm, CancellationToken ct)
        {
            if (id != vm.Id) return BadRequest();

            if (vm.UserRoleIds is null || vm.UserRoleIds.Count == 0)
                ModelState.AddModelError(nameof(vm.UserRoleIds), "Sélectionne au moins un rôle.");

            if (!ModelState.IsValid)
            {
                var allRoles = await _userService.GetRolesAsync();
                vm.Roles = allRoles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name });
                return View(vm);
            }

            try
            {
                var updated = await _userService.UpdateAsync(id, vm);
                TempData["Toast.Message"] = $"Utilisateur « {updated.UserName} » mis à jour.";
                TempData["Toast.Type"] = "success";
            }
            catch (KeyNotFoundException)
            {
                TempData["Toast.Message"] = $"Utilisateur #{id} introuvable.";
                TempData["Toast.Type"] = "danger";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Toast.Message"] = "Erreur lors de la mise à jour.";
                TempData["Toast.Type"] = "danger";

                var allRoles = await _userService.GetRolesAsync();
                vm.Roles = allRoles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name });
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "SuperMamanRelais")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model, CancellationToken ct)
        {
            if (model.UserRoleIds is null || model.UserRoleIds.Count == 0)
                ModelState.AddModelError(nameof(model.UserRoleIds), "Sélectionne au moins un rôle.");

            var existCourriel = await _userService.GetByCourrielAsync(model.UserName);
            if (existCourriel)
                ModelState.AddModelError(nameof(model.UserName), "L'adresse courriel est déjà utilisée.");

            if (!ModelState.IsValid)
            {
                var roles = await _userService.GetRolesAsync();
                model.Roles = [.. roles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name })];
                return View(model);
            }

            try
            {
                var created = await _userService.CreateAsync(model);
                if (created is null)
                {
                    ModelState.AddModelError("", "Erreur API lors de la création.");
                }
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            if (!ModelState.IsValid)
            {
                var roles = await _userService.GetRolesAsync();
                model.Roles = roles.Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name }).ToList();
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "SuperMamanRelais")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id, string? status, string? userName)
        {
            var ok = await _userService.ActivateAsync(id);
            var who = !string.IsNullOrWhiteSpace(userName) ? userName : $"#{id}";

            TempData["Toast.Message"] = ok
                ? $"Utilisateur « {who} » activé."
                : $"Échec de l’activation pour « {who} ».";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index), new { status });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id, string? status, string? userName)
        {
            var ok = await _userService.DeactivateAsync(id);
            var who = !string.IsNullOrWhiteSpace(userName) ? userName : $"#{id}";

            TempData["Toast.Message"] = ok
                ? $"Utilisateur « {who} » désactivé."
                : $"Échec de la désactivation pour « {who} ».";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index), new { status });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ChangePassword()
        {
            if (!_userService.HasResetToken()) return RedirectToAction("Login", "Auth");
            return View(new UserChangePasswordViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(UserChangePasswordViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var result = await _userService.ChangePasswordAsync(vm.NewPassword);
            if (result != "success")
            {
                ModelState.AddModelError("", result switch
                {
                    "invalid_reset_token" => "Jeton invalide ou expiré.",
                    "password_unchanged" => "Le nouveau mot de passe doit être différent.",
                    "user_not_found" => "Utilisateur introuvable.",
                    _ => "Erreur inconnue."
                });
                return View(vm);
            }

            TempData["Toast.Message"] = "Mot de passe réinitialisé. Connecte-toi.";
            TempData["Toast.Type"] = "success";
            return RedirectToAction("Login", "Auth");
        }

        [Authorize(Policy = "SuperMamanRelais")]
        [HttpPost]
        public async Task<IActionResult> ReinitialiserMotDePasse(int idUser)
        {
            var user = await _userService.GetById(idUser);
            if (!ModelState.IsValid) return View(user);

            var motDePasse = await _userService.ReinitialiserMotDePasse(user.Id);
            if (motDePasse == null)
            {
                TempData["Toast.Message"] = "Échec de réinitialisation du mot de passe.";
                TempData["Toast.Type"] = "danger";
                return RedirectToAction("Edit", "Users", new { id = user.Id });
            }

            TempData["Toast.Message"] = "Le mot de passe a été réinitialisé.";
            TempData["Toast.Type"] = "success";

            TempData["NouveauMotDePasse"] = motDePasse;
            return RedirectToAction("Edit", "Users", new { id = user.Id }, fragment: "buttonReinitialisation");
        }

    }
}
