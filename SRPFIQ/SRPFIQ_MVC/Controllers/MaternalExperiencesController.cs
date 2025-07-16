using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;
namespace SRPFIQ_MVC.Controllers
{
    public class MaternalExperiencesController : Controller
    {
        private readonly IMaternalExperiencesService _maternalExperiencesService;
        public MaternalExperiencesController(IMaternalExperiencesService maternalExperiencesService)
        {
            _maternalExperiencesService = maternalExperiencesService ?? throw new ArgumentNullException(nameof(maternalExperiencesService));
        }

        // GET: MaternalExperiencesController
        public async Task<ActionResult>Index()
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetAllMaternalExperiencesAsync();
            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            if (maternalExperiencesService == null) return NotFound();
            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MaternalExperiencesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaternalExperiencesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _maternalExperiencesService.CreateMaternalExperiencesAsync(maternalExperience);
                return RedirectToAction(nameof(Index));
            }
           
            return View();
        }

        // GET: MaternalExperiencesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MaternalExperiencesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MaternalExperiencesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _maternalExperiencesService.UpdateMaternalExperiencesAsync(id, maternalExperience);

                return RedirectToAction(nameof(Edit));
            }
            return View(maternalExperience);
        }

        // GET: MaternalExperiencesController/Delete/5
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MaternalExperiencesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var maternalExperience = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            return RedirectToAction(nameof(Index), "maternalExperiences");
        }
    }
}
