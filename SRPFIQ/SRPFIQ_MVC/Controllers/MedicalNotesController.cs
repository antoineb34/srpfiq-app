using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;
using System.Security.Claims;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "2,5")]
    public class MedicalNotesController : Controller
    {
        private readonly IMedicalNoteService _MedicalNotesService;
        public MedicalNotesController(IMedicalNoteService MedicalNotesService)
        {
            _MedicalNotesService = MedicalNotesService ?? throw new ArgumentNullException(nameof(MedicalNotesService));
        }

        // GET: MedicalNotesController
        public async Task<ActionResult>Index(int idRequest)
        {
            var MedicalNotesService = await _MedicalNotesService.GetAllMedicalNotesByIdRequestAsync(idRequest);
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
        [HttpGet]
        public ActionResult Create(int idRequest)
        {
            HttpContext.Session.SetInt32("IdRequest", idRequest);
            ViewBag.ReturnAction = HttpContext.Session.GetString("returnAction") ?? "Details";

            return RedirectToAction("CreateClean");
        }

        [HttpGet]
        public ActionResult CreateClean()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;
            var model = new MedicalNotesViewModel { IdRequest = idRequest };
            return View("Create", model);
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
                try
                {
                    medicalNote.IdUser = Int32.Parse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    await _MedicalNotesService.CreateMedicalNotesAsync(medicalNote);
                    TempData["Toast.Message"] = "Votre note médicale a été ajoutée.";
                    TempData["Toast.Type"] = "success";
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur ! Votre note médicale n'a pas pu être ajoutée.";
                    TempData["Toast.Type"] = "danger";

                    return View(medicalNote);
                }

                HttpContext.Session.Remove("IdRequest");
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = medicalNote.IdRequest }, fragment: "interventions");
            }

            return View(medicalNote);
        }

        // GET: MedicalNotesController/Edit/5
        public async Task<ActionResult> Edit(int id, int numMedicalNote)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalNote = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (medicalNote == null) return NotFound();

            ViewBag.NumMedicalNote = numMedicalNote;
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
                try
                {
                    var updated = await _MedicalNotesService.UpdateMedicalNotesAsync(id, medicalNote);
                    TempData["Toast.Message"] = $"La note médicale a été mise à jour.";
                    TempData["Toast.Type"] = "success";
                }
                catch (KeyNotFoundException)
                {
                    TempData["Toast.Message"] = $"La note médicale n'a pas été trouvée.";
                    TempData["Toast.Type"] = "danger";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur lors de la mise à jour.";
                    TempData["Toast.Type"] = "danger";

                    return View(medicalNote);
                }
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = medicalNote.IdRequest }, fragment: "interventions");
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
