using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Middleware;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles="5")]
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

        public async Task<IActionResult> Delete(int id, string nom)
        {
            var ok = await _resourceCategoriesService.DeleteAsync(id);

            TempData["Toast.Message"] = ok
                 ? $"La catégorie « {nom} » a été supprimée"
                 : $"La catégorie « {nom} » n'a pas pu être supprimée.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(int id, string nom)
        {
            var ok = await _resourceCategoriesService.ActivateAsync(id);

            TempData["Toast.Message"] = ok
                 ? $"La catégorie « {nom} » a été activée"
                 : $"La catégorie « {nom} » n'a pas pu être activée.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(int id, string nom)
        {
            var ok = await _resourceCategoriesService.DeactivateAsync(id);

            TempData["Toast.Message"] = ok
                ? $"La catégorie « {nom} » a été désactivée"
                : $"La catégorie « {nom} » n'a pas pu être désactivée.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }
    }
}

