using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Controllers
{
    public class ResourceCitiesController : Controller
    {
        private readonly IResourceCitiesService _resourcesService;

        public ResourceCitiesController(IResourceCitiesService resourcesService)
        {
            _resourcesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
        }

        // GET: Resources
        public async Task<IActionResult> Index()
        {
            var resources = await _resourcesService.GetAllAsync();
            return View(resources);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ResourceCitiesViewModel model)
        {
            if (!ModelState.IsValid)
                RedirectToAction("Index");

            await _resourcesService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id, string? status, string? userName)
        {
            var ok = await _resourcesService.ActivateAsync(id);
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
            var ok = await _resourcesService.DeactivateAsync(id);
            var who = !string.IsNullOrWhiteSpace(userName) ? userName : $"#{id}";

            TempData["Toast.Message"] = ok
                ? $"Utilisateur « {who} » désactivé."
                : $"Échec de la désactivation pour « {who} ».";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index), new { status });
        }
    }
}