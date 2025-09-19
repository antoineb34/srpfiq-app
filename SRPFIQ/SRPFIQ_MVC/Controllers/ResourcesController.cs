using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Controllers
{
    public class ResourcesController : Controller
    {
        private readonly IResourcesService _resourcesService;

        public ResourcesController(IResourcesService resourcesService)
        {
            _resourcesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
        }

        // GET: Resources
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var resources = await _resourcesService.GetAllAsync(start, limit);
            return View(resources);
        }

        // GET: Resources/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ResourceCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _resourcesService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: Resources/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();

            ViewBag.Cities = await _resourcesService.GetAllCitiesAsync();
            ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();

            return View(resource);
        }

        // POST: Resources/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ResourceViewModel model, int[] SelectedCategoryIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Cities = await _resourcesService.GetAllCitiesAsync();
                ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();
                return View(model);
            }

            // On complète les categories sélectionnées
            //model.SelectedCategoryIds = SelectedCategoryIds;

            await _resourcesService.UpdateAsync(id, model);

            return RedirectToAction(nameof(Index));
        }

        // GET: Resources/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();
            return View(resource);
        }

        // GET: Resources/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();
            return View(resource);
        }

        // POST: Resources/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _resourcesService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

