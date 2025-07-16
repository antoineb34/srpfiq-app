using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;
namespace SRPFIQ_MVC.Controllers
{
    public class MedicalNotesController : Controller
    {
        private readonly IMedicalNoteService _MedicalNotesService;
        public MedicalNotesController(IMedicalNoteService MedicalNotesService)
        {
            _MedicalNotesService = MedicalNotesService ?? throw new ArgumentNullException(nameof(MedicalNotesService));
        }

        // GET: MedicalNotesController
        public async Task<ActionResult>Index()
        {
            var MedicalNotesService = await _MedicalNotesService.GetAllMedicalNotesAsync();
            return View(MedicalNotesService);
        }

        // GET: MedicalNotesController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var MedicalNotesService = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (MedicalNotesService == null) return NotFound();
            return View(MedicalNotesService);
        }

        // GET: MedicalNotesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MedicalNotesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MedicalNotesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.CreateMedicalNotesAsync(maternalExperience);
                return RedirectToAction(nameof(Index));
            }
           
            return View();
        }

        // GET: MedicalNotesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MedicalNotesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MedicalNotesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.UpdateMedicalNotesAsync(id, maternalExperience);

                return RedirectToAction(nameof(Edit));
            }
            return View(maternalExperience);
        }

        // GET: MedicalNotesController/Delete/5
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MedicalNotesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var maternalExperience = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            return RedirectToAction(nameof(Index), "MedicalNotes");
        }
    }
}
