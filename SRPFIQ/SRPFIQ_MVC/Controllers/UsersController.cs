using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_ApplicationCore.Services;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Controllers
{
    public class UsersController(IUserService userService) : Controller
    {
        private readonly IUserService _userService = userService;

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            return View(users);
        }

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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model, CancellationToken ct)
        {
            if (model.UserRoleIds is null || model.UserRoleIds.Count == 0)
                ModelState.AddModelError(nameof(model.UserRoleIds), "Sélectionne au moins un rôle.");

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

    }
}
