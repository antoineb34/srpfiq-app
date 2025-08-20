using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Models.Meeting;

namespace SRPFIQ_MVC.Controllers
{
    public class MeetingsController : Controller
    {
        private readonly IMeetingsService _meetingsService;

        public MeetingsController(IMeetingsService meetingsService)
        {
            _meetingsService = meetingsService ?? throw new ArgumentNullException(nameof(meetingsService));
        }

        // GET: Meetings
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var paginatedMeetings = await _meetingsService.GetAllAsync(start, limit);
            return View(paginatedMeetings);
        }

        // GET: Meetings/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return View(meeting);
        }

        // GET: Meetings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Meetings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MeetingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _meetingsService.CreateAsync(model);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Meetings/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return View(meeting);
        }

        // POST: Meetings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeetingsViewModel model)
        {
            if (id != model.ID)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _meetingsService.UpdateAsync(id, model);
                return RedirectToAction(nameof(Index));
            }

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _meetingsService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

