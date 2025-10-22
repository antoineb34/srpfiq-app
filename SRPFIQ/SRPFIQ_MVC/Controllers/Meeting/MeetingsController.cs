using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.DTOs.MeetingStats;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.MaternalExperiences;
using SRPFIQ_MVC.Models.Meeting;
using System.Data;
using System.Security.Claims;
using static SRPFIQ_MVC.Services.Requests.RequestService;

namespace SRPFIQ_MVC.Controllers
{
    public class MeetingsController : Controller
    {
        private readonly IMeetingsService _meetingsService;
        private readonly IUserService _usersService;
        private readonly IRequestService _requestService;

        public MeetingsController(IMeetingsService meetingsService, IUserService userService, IRequestService requestService)
        {
            _meetingsService = meetingsService ?? throw new ArgumentNullException(nameof(meetingsService));
            _usersService = userService ?? throw new ArgumentNullException(nameof(meetingsService));
            _requestService = requestService ?? throw new ArgumentNullException(nameof(requestService));
        }

        // GET: Meetings/Details/5
        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, meeting.IdRequest, User, "details", meeting.IdUser);

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                AccessCheckCode.RedirectAction => RedirectToAction("Edit", "Meetings", new { id }),
                _ => View(meeting) // Ok
            };
        }

        // GET: Meetings/Create
        [HttpGet]
        public async Task<ActionResult>CreateCleaner(int idRequest)
        {
            HttpContext.Session.SetInt32("IdRequest", idRequest);
            return RedirectToAction("Create");
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;

            var access = await _requestService.RequestAccessManagement(_requestService, idRequest, User, "create");
            var meeting = new MeetingsViewModel { IdRequest = idRequest };

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                _ => View("Create", meeting) // Ok
            };
        }

        // POST: Meetings/Create
        [HttpPost]
        public async Task<ActionResult> Create(MeetingsViewModel meeting)
        {
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            var meetings = await _meetingsService.GetAllByIdRequestAsync(meeting.IdRequest, roles, 0, 9999);
            meeting.MeetingNumber = meetings.Count() + 1;
            meeting.IdUser = Int32.Parse(User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (ModelState.IsValid)
            {
                try
                {
                    await _meetingsService.CreateAsync(meeting);
                    TempData["Toast.Message"] = "Votre note de suivi a été ajoutée.";
                    TempData["Toast.Type"] = "success";
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur ! Votre note de suivi n'a pas pu être ajoutée.";
                    TempData["Toast.Type"] = "danger";

                    return View(meeting);
                }
                HttpContext.Session.Remove("IdRequest");
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = meeting.IdRequest }, fragment: "meetings");
            }

            return View(meeting);
        }

        // GET: Meetings/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, meeting.IdRequest, User, "edit", meeting.IdUser);

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                AccessCheckCode.RedirectAction => RedirectToAction("Details", "Meetings", new { id }),
                _ => View(meeting) // Ok
            };
        }

        // POST: Meetings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeetingsViewModel meeting)
        {
            if (id != meeting.ID) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var updated = await _meetingsService.UpdateAsync(id, meeting);
                    TempData["Toast.Message"] = $"Le suivi # {meeting.MeetingNumber} a été mise à jour.";
                    TempData["Toast.Type"] = "success";
                }
                catch (KeyNotFoundException)
                {
                    TempData["Toast.Message"] = $"Le suivi # {meeting.MeetingNumber} n'a pas été trouvée.";
                    TempData["Toast.Type"] = "danger";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur lors de la mise à jour.";
                    TempData["Toast.Type"] = "danger";

                    return View(meeting);
                }

                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = meeting.IdRequest }, fragment: "meetings");
            }

            return View(meeting);
        }

        public async Task<IActionResult> RapportTemps(int id)
        {
            var rolesDTO = await _usersService.GetRolesAsync();
            var roles = rolesDTO.Select(r => new { r.Id, r.Name }).Where(r => r.Id != 3 && r.Id != 4).ToList();
            var folioNumber = (await _requestService.GetByIdAsync(id))?.FolioNumber;

            foreach (var role in roles)
            {
                var stats = await _meetingsService.GetMeetingsByRoleAsync(id, role.Id);
                ViewData[$"meetings_{role.Name}"] = stats; 
            }
            var model = new RapportTempsViewModel
            {
                IdRequest = id,
                Roles = roles.Select(r => r.Name).ToList()
            };
            ViewBag.ReturnAction = HttpContext.Session.GetString("returnAction");
            ViewBag.FolioNumber = folioNumber;

            return View(model);
        }
    }
}

