using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;

namespace SRPFIQ_MVC.Controllers
{
    public class ResourcesController : Controller
    {
        private readonly IResourcesService _resourcesService;

        public ResourcesController(IResourcesService resourcesService)
        {
            _resourcesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
        }
        // GET: ResourcesController
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var paginatedResources = await _resourcesService.GetAllAsync(start, limit);
            return View(paginatedResources);
        }

        // GET: ResourcesController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();
            return View(resource);
        }

        // GET: ResourcesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ResourcesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ResourcesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ResourcesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ResourcesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ResourcesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
