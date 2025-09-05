using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Controllers
{
    public class RequestController : Controller
    {
        private readonly IRequestService _requestService;
        private readonly IMedicalNoteService _medicalNotesService;
        private readonly IMaternalExperiencesService _maternalExperiencesService;
        private readonly IMeetingsService _meetingService;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;

        public RequestController(IRequestService requestService, IMedicalNoteService medicalNoteService, IMaternalExperiencesService maternalExperiencesService, IMeetingsService meetingsService, IQuestionnaireAnswerService questionnaireAnswerService)
        {
            _requestService = requestService;
            _medicalNotesService = medicalNoteService;
            _maternalExperiencesService = maternalExperiencesService;
            _meetingService = meetingsService;
            _questionnaireAnswerService = questionnaireAnswerService;
        }

        // GET: Request
        public async Task<IActionResult> Index(string mode, string sortBy, string sortDirection, int start = 0, int limit = 10)
        {
            HttpContext.Session.SetString("mode", mode);
            if (sortBy != "default")
            {
                HttpContext.Session.SetString("sortBy", sortBy);
                HttpContext.Session.SetString("sortDirection", sortDirection);
            }
            else
            {
                HttpContext.Session.SetString("sortBy", "default");
                HttpContext.Session.SetString("sortDirection", "default");
            }

            IFormCollection form = new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>());
            if (Request.Method == "POST" && Request.HasFormContentType)
            {
                 form = Request.Form;
            }

            var requests = await _requestService.GetAllAsync(form, mode, sortBy, sortDirection, start, limit);
            return View(requests);
        }


        // GET: Request/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _requestService.GetByIdAsync(id);

            ViewBag.MedicalNotes = await _medicalNotesService.GetAllMedicalNotesByIdRequestAsync(id);
            ViewBag.MaternalExperiences = await _maternalExperiencesService.GetAllMaternalExperiencesByIdRequestAsync(id);
            ViewBag.Meetings = await _meetingService.GetAllByIdRequestAsync(id);
            ViewBag.QuestionnaireAnswer = await _questionnaireAnswerService.GetAllByIdRequestAsync(id);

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
            return RedirectToAction(nameof(Index), new { mode="default", sortBy= "default", sortDirection="default" });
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
