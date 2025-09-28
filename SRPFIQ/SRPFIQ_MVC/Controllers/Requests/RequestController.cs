using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Request;
using System.Security.Claims;

namespace SRPFIQ_MVC.Controllers
{
    public class RequestController : Controller
    {
        private readonly IRequestNoteService _requestNoteService;
        private readonly IRequestService _requestService;
        private readonly IMedicalNoteService _medicalNotesService;
        private readonly IMaternalExperiencesService _maternalExperiencesService;
        private readonly IMeetingsService _meetingService;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IUserService _userService;
        private readonly IQuestionnaireService _questionnaireService;

        public RequestController(IRequestNoteService requestNoteService, IRequestService requestService, IMedicalNoteService medicalNoteService, IMaternalExperiencesService maternalExperiencesService, IMeetingsService meetingsService, IQuestionnaireAnswerService questionnaireAnswerService, IUserService userService, IQuestionnaireService questionnaireService)
        {
            _requestNoteService = requestNoteService;
            _requestService = requestService;
            _medicalNotesService = medicalNoteService;
            _maternalExperiencesService = maternalExperiencesService;
            _meetingService = meetingsService;
            _questionnaireAnswerService = questionnaireAnswerService;
            _userService = userService;
            _questionnaireService = questionnaireService;
        }

        // GET: Request
        public async Task<IActionResult> Index(string requestStatus="default", string sortBy="default", string sortDirection="default", int start = 0, int limit = 10)
        {
            HttpContext.Session.SetString("requestStatus", requestStatus);
            HttpContext.Session.SetString("sortBy", sortBy);
            HttpContext.Session.SetString("sortDirection", sortDirection);
            HttpContext.Session.SetString("returnAction", "Index");

            string id = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            var requests = await _requestService.GetAllAsync(requestStatus, sortBy, sortDirection, id, roles, start, limit);
            return View(requests);
        }

        // GET: Request
        public async Task<IActionResult> Search(string sortBy = "default", string sortDirection = "default", int start = 0, int limit = 10)
        {
            HttpContext.Session.SetString("sortBy", sortBy);
            HttpContext.Session.SetString("sortDirection", sortDirection);
            HttpContext.Session.SetString("returnAction", "Search");

            string requestStatus = string.IsNullOrEmpty(HttpContext.Session.GetString("requestStatus")) ? "default" : HttpContext.Session.GetString("requestStatus");
            
            IFormCollection form;
            if (Request.Method == "POST" && Request.HasFormContentType)
            {
                form = Request.Form;
                requestStatus = form["requestStatus"];
                var maternalExperiences = form["MaternalExperiences"];
                var evalStatus = form["evalStatus"];
            }
            else
            {
                form = new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
                    { "requestStatus", "default" },
                    { "evalStatus", new Microsoft.Extensions.Primitives.StringValues(Array.Empty<string>()) },
                    { "FolioNumber", "" },
                    { "FirstName", "" },
                    { "LastName", "" },
                    { "MaternalExperiences", new Microsoft.Extensions.Primitives.StringValues(Array.Empty<string>()) },
                    { "UserId", "" }
                });
            }
            HttpContext.Session.SetString("requestStatus", requestStatus);

            var requests = await _requestService.GetSearchAsync(form, sortBy, sortDirection, start, limit);
           
            var users = await _userService.GetActualAssignedUsersAsync(requestStatus);
            ViewBag.Users = users;

            var userId = HttpContext.Session.GetString("UserId") ?? "";
            var benevoleRecherche = !string.IsNullOrEmpty(userId) ? users.FirstOrDefault(u => u.Id.ToString() == userId) : null;

            var fullname = benevoleRecherche != null ? $"{benevoleRecherche.LastName} {benevoleRecherche.FirstName}" : "";
            ViewBag.FullName = fullname;
            return View(requests);
        }

        [HttpPost]
        public IActionResult ResetSearch()
        {
            _requestService.ResetSearch();
            return RedirectToAction("Search");
        }

        // GET: Request/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _requestService.GetByIdAsync(id);
            if (request == null) return NotFound();
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            ViewBag.MedicalNotes = await _medicalNotesService.GetAllMedicalNotesByIdRequestAsync(id);
            ViewBag.MaternalExperiences = await _maternalExperiencesService.GetAllMaternalExperiencesByIdRequestAsync(id);
            ViewBag.Meetings = await _meetingService.GetAllByIdRequestAsync(id, roles);
            ViewBag.Users = await _userService.GetAllAsync();
            ViewBag.NbNotes = await _requestNoteService.GetNotesCountAsync(id, roles);
            ViewBag.ReturnAction = HttpContext.Session.GetString("returnAction");
            ViewBag.RequestStatus = HttpContext.Session.GetString("requestStatus");
            ViewBag.SortBy = HttpContext.Session.GetString("sortBy");
            ViewBag.SortDirection = HttpContext.Session.GetString("sortDirection");

            //Récupérer le questionnaire actif
            var activeQuestionnaire = await _questionnaireService.GetActiveQuestionnaireAsync();
            QuestionnaireAnswersDTO? questionnaireAnswer = null;

            if (activeQuestionnaire != null)
            {
                questionnaireAnswer = await _questionnaireAnswerService
                    .GetByRequestAndQuestionnaireAsync(id, activeQuestionnaire.ID);
            }

            ViewBag.QuestionnaireAnswer = questionnaireAnswer;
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

        [HttpPost]
        public async Task<ActionResult> ChangeStatusRequest(int id, RequestViewModel request, string status)
        {
            string idUserClosedBy = status == "close" ? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value : null;
            request.IdUserClosedBy = status == "close" ? Int32.Parse(idUserClosedBy) : null;

            await _requestService.ChangeStatusRequestAsync(id, request);
            var url = Url.Action("Details", "Request", new { id = id });
            return Redirect(url);
        }

        // GET: Request/Delete/5
        public async Task<ActionResult> Delete(int id)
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
