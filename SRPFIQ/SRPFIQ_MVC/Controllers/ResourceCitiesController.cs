using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "5")]
    public class ResourceCitiesController : Controller
    {
        private readonly IResourceCitiesService _resourcesCitiesService;

        public ResourceCitiesController(IResourceCitiesService resourcesService)
        {
            _resourcesCitiesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
        }

        // GET: Resources
        public async Task<IActionResult> Index()
        {
            var resources = await _resourcesCitiesService.GetAllAsync();
            return View(resources);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ResourceCitiesViewModel model)
        {
            if (!ModelState.IsValid)
                RedirectToAction("Index");

            await _resourcesCitiesService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(int id, string nom)
        {
            var ok = await _resourcesCitiesService.ActivateAsync(id);
            TempData["Toast.Message"] = ok
                 ? $"Le quartier « {nom} » a été activé"
                 : $"Le quartier « {nom} » n'a pas pu être activé.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(int id, string nom)
        {
            var ok = await _resourcesCitiesService.DeactivateAsync(id);
            TempData["Toast.Message"] = ok
                 ? $"Le quartier « {nom} » a été désactivé"
                 : $"Le quartier « {nom} » n'a pas pu être désactivé.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, string nom)
        {
            var ok = await _resourcesCitiesService.DeleteAsync(id);

            TempData["Toast.Message"] = ok
                 ? $"Le quartier « {nom} » a été supprimé"
                 : $"Le quartier « {nom} » n'a pas pu être supprimé.";
            TempData["Toast.Type"] = ok ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }
    }
}