using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Requests;
using SRPFIQ_MVC.Services.Requests;
using System.Data;
using System.Security.Claims;
using static SRPFIQ_MVC.Services.Requests.RequestService;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize]
    public class RequestNoteController : Controller
    {
        private readonly IRequestNoteService _requestNoteService;
        private readonly IRequestService _requestService;
        private readonly IUserService _userService;

        public RequestNoteController(IRequestNoteService requestNoteService, IRequestService requestService, IUserService userService)
        {
            _requestNoteService = requestNoteService;
            _requestService = requestService;
            _userService = userService;
        }

        // GET: RequestNote
        public async Task<IActionResult> Index(int idRequest, string closed, int start = 0, int limit = 10)
        {
            var access = await _requestService.RequestAccessManagement(_requestService, idRequest, User, "index");

            // Gérer les redirections
            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");

            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");

            //Récupère les rôles de l'utilisateur connecté
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            ViewBag.Roles = roles;
            ViewBag.IdRequest = idRequest;
            ViewBag.Closed = HttpContext.Session.GetString("isClosedRequest") == "True";
            ViewBag.IdUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            var requestNotes = await _requestNoteService.GetAllAsync(idRequest, roles, start, limit);

            return View(requestNotes);
        }

        // GET: RequestNote
        public async Task<int> NotesCount(int idRequest)
        {
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            var requestNotesCount = await _requestNoteService.GetNotesCountAsync(idRequest, roles);

            return requestNotesCount;
        }

        // GET: RequestNote/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var note = await _requestNoteService.GetByIdAsync(id);
            if (note == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, note.IdRequest, User, "details", note.IdUser);

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                AccessCheckCode.RedirectAction => RedirectToAction("Edit", "RequestNote", new { id }),
                _ => View(note) // Ok
            };  
        }

        public async Task<ActionResult> CreateCleaner(int idRequest)
        {
            HttpContext.Session.SetInt32("IdRequest", idRequest);
            return RedirectToAction("Create");
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;

            var access = await _requestService.RequestAccessManagement(_requestService, idRequest, User, "create");
            var requestNote = new RequestNoteViewModel { IdRequest = idRequest };

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                _ => View("Create", requestNote) // Ok
            };  
        }

        // POST: RequestNote/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestNoteViewModel requestNote)
        {
            requestNote.IdUser = Int32.Parse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (!ModelState.IsValid) return View(requestNote);

            try
            {
                await _requestNoteService.CreateAsync(requestNote);
                TempData["Toast.Message"] = "Votre note a été ajoutée.";
                TempData["Toast.Type"] = "success";
            }
            catch (Exception)
            {
                TempData["Toast.Message"] = "Erreur ! Votre note n'a pas pu être ajoutée.";
                TempData["Toast.Type"] = "danger";

                return View(requestNote);
            }
            return RedirectToAction(actionName: "Index", controllerName: "RequestNote", routeValues: new { idRequest = requestNote.IdRequest }, fragment: "Notes");
        }

        // GET: RequestNote/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var requestNote = await _requestNoteService.GetByIdAsync(id);
            if (requestNote == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, requestNote.IdRequest, User, "edit", requestNote.IdUser);

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                AccessCheckCode.RedirectAction => RedirectToAction("Details", "RequestNote", new { id }),
                _ => View(requestNote) // Ok
            };
        }

        // POST: RequestNote/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestNoteViewModel requestNote)
        {
            if (id != requestNote.ID) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var updated = await _requestNoteService.UpdateAsync(id, requestNote);
                    TempData["Toast.Message"] = $"La note a été mise à jour.";
                    TempData["Toast.Type"] = "success";
                }
                catch (KeyNotFoundException)
                {
                    TempData["Toast.Message"] = $"La note n'a pas été trouvée.";
                    TempData["Toast.Type"] = "danger";
                    return RedirectToAction(actionName: "Index", controllerName: "RequestNote", routeValues: new { idRequest = requestNote.IdRequest }, fragment: "Notes");
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur lors de la mise à jour.";
                    TempData["Toast.Type"] = "danger";

                    return View(requestNote);
                }

                return RedirectToAction(actionName: "Index", controllerName: "RequestNote", routeValues: new { idRequest = requestNote.IdRequest }, fragment: "Notes"); ;
            }

            return View(requestNote);
        }
    }
}

