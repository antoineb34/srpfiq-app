using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Models.MaternalExperiences;
using SRPFIQ_MVC.Models.Meeting;
using System.Data;
using System.Security.Claims;

namespace SRPFIQ_MVC.Controllers
{
    public class MeetingsController : Controller
    {
        private readonly IMeetingsService _meetingsService;
        private readonly IUserService _usersService;

        public MeetingsController(IMeetingsService meetingsService, IUserService userService)
        {
            _meetingsService = meetingsService ?? throw new ArgumentNullException(nameof(meetingsService));
            _usersService = userService ?? throw new ArgumentNullException(nameof(meetingsService));
        }

        // GET: Meetings
        [HttpGet]
        public async Task<ActionResult> Index(int idRequest, int start = 0, int limit = 10)
        {
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            var paginatedMeetings = await _meetingsService.GetAllByIdRequestAsync(idRequest, roles, start, limit);
            return View(paginatedMeetings);
        }

        // GET: Meetings/Details/5
        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return View(meeting);
        }

        // GET: Meetings/Create
        [HttpGet]
        public async Task<ActionResult>Create(int idRequest)
        {
            HttpContext.Session.SetInt32("IdRequest", idRequest);
            return RedirectToAction("CreateClean");
        }

        [HttpGet]
        public async Task<ActionResult> CreateClean()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;
            var meeting = new MeetingsViewModel { IdRequest = idRequest };

            return View("Create", meeting);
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
            meeting.IdUser = Int32.Parse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (ModelState.IsValid)
            {
                await _meetingsService.CreateAsync(meeting);
                HttpContext.Session.Remove("IdRequest");
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = meeting.IdRequest }, fragment: "Meetings");
            }

            return View(meeting);
        }

        // GET: Meetings/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null) return NotFound();

            return View(meeting);
        }

        // POST: Meetings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeetingsViewModel meeting)
        {
            if (id != meeting.ID) return BadRequest();

            if (ModelState.IsValid)
            {
                await _meetingsService.UpdateAsync(id, meeting);
                return RedirectToAction(nameof(Edit));
            }

            return View(meeting);
        }

        public async Task<IActionResult> RapportTemps(int id)
        {
            var rolesDTO = await _usersService.GetRolesAsync();
            var roles = rolesDTO.Select(r => new { r.Id, r.Name }).Where(r => r.Id != 3 && r.Id != 4).ToList();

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

            return View(model);
        }

        // GET: Meetings/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return View(meeting);
        }

        // POST: Meetings/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _meetingsService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

