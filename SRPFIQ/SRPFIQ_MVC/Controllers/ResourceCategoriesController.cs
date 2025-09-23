using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Controllers
{
    public class ResourceCategoriesController : Controller
    {
        private readonly IResourceCategoriesService _resourceCategoriesService;

        public ResourceCategoriesController(IResourceCategoriesService resourcesService)
        {
            _resourceCategoriesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
        }

        // GET: Resources
        public async Task<IActionResult> Index()
        {
            var resources = await _resourceCategoriesService.GetAllAsync();
            return View(resources);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ResourceCategoriesViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            await _resourceCategoriesService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _resourceCategoriesService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id, string? status, string? userName)
        {
            var ok = await _resourceCategoriesService.ActivateAsync(id);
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
            var ok = await _resourceCategoriesService.DeactivateAsync(id);
            var who = !string.IsNullOrWhiteSpace(userName) ? userName : $"#{id}";

            TempData["Toast.Message"] = ok
                ? $"Utilisateur « {who} » désactivé."
                : $"Échec de la désactivation pour « {who} ».";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index), new { status });
        }
    }
}

