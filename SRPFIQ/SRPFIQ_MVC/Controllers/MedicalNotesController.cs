using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.MaternalExperiences;
using System.Security.Claims;
using static SRPFIQ_MVC.Services.Requests.RequestService;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "2,5")]
    public class MedicalNotesController : Controller
    {
        private readonly IMedicalNoteService _MedicalNotesService;
        private readonly IRequestService _requestService;

        public MedicalNotesController(IMedicalNoteService MedicalNotesService, IRequestService requestService)
        {
            _MedicalNotesService = MedicalNotesService ?? throw new ArgumentNullException(nameof(MedicalNotesService));
            _requestService = requestService;
        }

        // GET: MedicalNotesController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var medicalNotesService = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (medicalNotesService == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, medicalNotesService.IdRequest, User, "details", medicalNotesService.IdUser);

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                AccessCheckCode.RedirectAction => RedirectToAction("Edit", "MedicalNotes", new { id }),
                _ => View(medicalNotesService) // Ok
            };
        }

        // GET: MedicalNotesController/Create
        [HttpGet]
        public ActionResult CreateCleaner(int idRequest)
        {
            ViewBag.ReturnAction = HttpContext.Session.GetString("returnAction") ?? "Details";

            return RedirectToAction("Create");
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;
            var medicalNote = new MedicalNotesViewModel { IdRequest = idRequest };

            var access = await _requestService.RequestAccessManagement(_requestService, idRequest, User, "create");

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                _ => View("Create", medicalNote) // Ok
            };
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
                    medicalNote.IdUser = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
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
            var medicalNote = await _MedicalNotesService.GetMedicalNotesByIdAsync(id);
            if (medicalNote == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, medicalNote.IdRequest, User, "edit", medicalNote.IdUser);

            // Gérer les redirections
            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");

            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");

            if (access == AccessCheckCode.RedirectAction)
                return RedirectToAction("Details", "MedicalNotes", new { id, numMedicalNote });
            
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
    }
}
