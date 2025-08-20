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
            var MedicalNotesService = await _MedicalNotesService.GetAllMedicalNotesByIdRequestAsync(7);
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
        public async Task<ActionResult> Create(MedicalNotesViewModel medicalNote)
        {
            if (DateTime.TryParse($"{medicalNote.EventDateOnly} {medicalNote.EventTimeOnly}", out var fullDateTime))
            {
                medicalNote.EventDate = fullDateTime;
            }
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.CreateMedicalNotesAsync(medicalNote);
                return RedirectToAction(nameof(Index));
            }
           
            return View(medicalNote);
        }

        // GET: MedicalNotesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalNote = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (medicalNote == null) return NotFound();
            return View(medicalNote);
        }

        // POST: MedicalNotesController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, MedicalNotesViewModel medicalNote)
        {
            if (DateTime.TryParse($"{medicalNote.EventDateOnly} {medicalNote.EventTimeOnly}", out var fullDateTime))
            {
                medicalNote.EventDate = fullDateTime;
            }
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.UpdateMedicalNotesAsync(id, medicalNote);

                return RedirectToAction(nameof(Edit));
            }
            return View(medicalNote);
        }

        // GET: MedicalNotesController/Delete/5
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalNote = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (medicalNote == null) return NotFound();
            return View(medicalNote);
        }

        // POST: MedicalNotesController/Delete/5
        [HttpPost]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var medicalNote = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            return RedirectToAction(nameof(Index), "MedicalNotes");
        }
    }
}
