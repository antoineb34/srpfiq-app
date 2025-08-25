using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Meeting;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Controllers
{
    public class RequestController : Controller
    {
        private readonly IRequestService _requestService;
        private readonly IMedicalNoteService _medicalNotes;
        private readonly IMaternalExperiencesService _maternalExperiences;
        private readonly IMeetingsService _meetingService;

        public RequestController(IRequestService requestService, IMedicalNoteService medicalNoteService, IMaternalExperiencesService maternalExperiencesService, IMeetingsService meetingsService)
        {
            _requestService = requestService;
            _medicalNotes = medicalNoteService;
            _maternalExperiences = maternalExperiencesService;
            _meetingService = meetingsService;
        }

        // GET: Request
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var requests = await _requestService.GetAllAsync(start, limit);
            return View(requests);
        }

        // GET: Request/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _requestService.GetByIdAsync(id);

            ViewBag.MedicalNotes = await _medicalNotes.GetAllMedicalNotesByIdRequestAsync(id);
            ViewBag.MaternalExperiences = await _maternalExperiences.GetAllMaternalExperiencesByIdRequestAsync(id);
            ViewBag.Meetings = await _meetingService.GetAllByIdRequestAsync(id);
           
            if (request == null) return NotFound();
            return View(request);
        }

        // GET: Request/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Request/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestViewModel request)
        {
            if (!ModelState.IsValid) return View(request);

            await _requestService.CreateAsync(request);
            return RedirectToAction(nameof(Index));
        }

        // GET: Request/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var request = await _requestService.GetByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        // POST: Request/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestViewModel request)
        {
            if (!ModelState.IsValid) return View(request);

            await _requestService.UpdateAsync(id, request);
            return RedirectToAction(nameof(Index));
        }

        // GET: Request/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _requestService.GetByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        // POST: Request/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _requestService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
