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
    }
}