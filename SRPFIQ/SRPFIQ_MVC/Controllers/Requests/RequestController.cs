using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Request;
using System.Security.Claims;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize]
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
            //Passe en session les informations du statut des dossiers cherchés, de tri de colonnes et la page sur laquelle le bouton de retour doit ramener.
            HttpContext.Session.SetString("RequestStatus", requestStatus);
            HttpContext.Session.SetString("sortBy", sortBy);
            HttpContext.Session.SetString("sortDirection", sortDirection);
            HttpContext.Session.SetString("returnAction", "Index");

            //Récupère l'id de l'utilisateur connecté
            string id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

            //Récupère les rôles de l'utilisateur connecté
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            //Appel au service pour récupérer les demandes triées et paginées que l'on passe à la vue.
            var requests = await _requestService.GetAllAsync(requestStatus, sortBy, sortDirection, id, roles, start, limit);
            return View(requests);
        }

        // GET: Request
        [HttpGet]
        [Authorize(Roles ="5")]
        public async Task<IActionResult> IndexSearch(string sortBy = "default", string sortDirection = "default", int start = 0, int limit = 10)
        {
            //Passe en session les informations de tri de colonnes et la page sur laquelle le bouton de retour doit ramener.
            HttpContext.Session.SetString("sortBy", sortBy);
            HttpContext.Session.SetString("sortDirection", sortDirection);
            HttpContext.Session.SetString("returnAction", "IndexSearch");

            string? requestStatus = string.IsNullOrEmpty(HttpContext.Session.GetString("RequestStatus")) ? "default" : HttpContext.Session.GetString("RequestStatus");
            
            IFormCollection form;

            form = new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                { "requestStatus", HttpContext.Session.GetString("RequestStatus") ?? "default" },
                { "evalStatus", new Microsoft.Extensions.Primitives.StringValues((HttpContext.Session.GetString("EvalStatus") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries) ?? new Microsoft.Extensions.Primitives.StringValues(Array.Empty<string>())) },
                { "FolioNumber", HttpContext.Session.GetString("FolioNumber") ?? "" },
                { "FirstName", HttpContext.Session.GetString("FirstName") ?? "" },
                { "LastName", HttpContext.Session.GetString("LastName") ?? "" },
                { "MaternalExperiences", new Microsoft.Extensions.Primitives.StringValues((HttpContext.Session.GetString("MaternalExperiences") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries) ?? new Microsoft.Extensions.Primitives.StringValues(Array.Empty<string>())) },
                { "UserId", HttpContext.Session.GetString("UserId") ?? "" }
            });

            //Appel au service de recherche des requêtes selon les filtres indiqués
            var requests = await _requestService.GetSearchAsync(form, sortBy, sortDirection, start, limit);
           
            //Récupère les dossiers recherchés assignés à l'utilisateur connecté et les place en viewbag
            var users = await _userService.GetActualAssignedUsersAsync(requestStatus ?? "default");
            ViewBag.Users = users;

            //Récupère l' id du bénévole recherché et, s'il existe, le récupère intégralement pour passer son nom complet au viewbag
            var userId = HttpContext.Session.GetString("UserId") ?? "";
            var benevoleRecherche = !string.IsNullOrEmpty(userId) ? users.FirstOrDefault(u => u.Id.ToString() == userId) : null;
            var fullname = benevoleRecherche != null ? $"{benevoleRecherche.LastName} {benevoleRecherche.FirstName}" : "";
            ViewBag.FullName = fullname;

            return View("Search", requests);
        }

        // POST: Request
        [HttpPost]
        [Authorize(Roles = "5")]
        public async Task<IActionResult> Search(string sortBy = "default", string sortDirection = "default", int start = 0, int limit = 10)
        {
            //Passe en session les informations de tri de colonnes et la page sur laquelle le bouton de retour doit ramener.
            HttpContext.Session.SetString("sortBy", sortBy);
            HttpContext.Session.SetString("sortDirection", sortDirection);
            HttpContext.Session.SetString("returnAction", "Search");

            string? requestStatus = string.IsNullOrEmpty(HttpContext.Session.GetString("RequestStatus")) ? "default" : HttpContext.Session.GetString("RequestStatus");

            IFormCollection form;

            /*Si une recherche a été effectuée, on récupère ses données dans le formulaire,
                sinon on lui passe des valeurs par défaut*/
            
                form = Request.Form;
                requestStatus = form["requestStatus"];
                var maternalExperiences = form["MaternalExperiences"];
                var evalStatus = form["evalStatus"];

            //passe en session le statut des dossiers recherchés (en cours (default), terminés, ou tous) et les cases cochées
            HttpContext.Session.SetString("RequestStatus", requestStatus ?? "default");

            //Appel au service de recherche des requêtes selon les filtres indiqués
            var requests = await _requestService.GetSearchAsync(form, sortBy, sortDirection, start, limit);

            //Récupère les dossiers recherchés assignés à l'utilisateur connecté et les place en viewbag
            var users = await _userService.GetActualAssignedUsersAsync(requestStatus ?? "default");
            ViewBag.Users = users;

            //Récupère l' id du bénévole recherché et, s'il existe, le récupère intégralement pour passer son nom complet au viewbag
            var userId = HttpContext.Session.GetString("UserId") ?? "";
            var benevoleRecherche = !string.IsNullOrEmpty(userId) ? users.FirstOrDefault(u => u.Id.ToString() == userId) : null;
            var fullname = benevoleRecherche != null ? $"{benevoleRecherche.LastName} {benevoleRecherche.FirstName}" : "";
            ViewBag.FullName = fullname;

            return View(requests);
        }

        [Authorize(Roles = "5")]
        public IActionResult ResetSearch()
        {
            //Appel le service qui va supprimer les informations de recherche en session
            _requestService.ResetSearch();
            return RedirectToAction("IndexSearch");
        }

        // GET: Request/Details/5
        public async Task<IActionResult> Details(int id)
        {
            //Récupère le dossier par son id
            var request = await _requestService.GetByIdAsync(id);
            if (request == null) return NotFound();

            //Récupère les rôles de l'utilisateur connecté
            var roles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            //Vérifie l'autorisation d'accès
            if (!roles.Contains("5"))
            {
                var idUser = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var isAssigned = await _requestService.IsRequestAssignedToUser(id, idUser);
                if (!isAssigned)
                {
                    return RedirectToAction("AccessDenied", "Error");
                }
            }

            /* pour le dossier demandé, place en viewbag :
             - les notes médicales
             - le vécu maternel
             - les notes de suivis
             - le nombre de notes de dossier
             - la liste des utilisateurs
             - les informations de session à transmettre au bouton retour : page de retour, statut du dossier, informations de tri*/

            ViewBag.MedicalNotes = await _medicalNotesService.GetAllMedicalNotesByIdRequestAsync(id);
            ViewBag.MaternalExperiences = await _maternalExperiencesService.GetAllMaternalExperiencesByIdRequestAsync(id);
            ViewBag.Meetings = await _meetingService.GetAllByIdRequestAsync(id, roles);
            ViewBag.NbNotes = await _requestNoteService.GetNotesCountAsync(id, roles);
            ViewBag.Users = await _userService.GetAllAsync();

            ViewBag.ReturnAction = HttpContext.Session.GetString("returnAction");
            ViewBag.RequestStatus = HttpContext.Session.GetString("RequestStatus");
            ViewBag.SortBy = HttpContext.Session.GetString("sortBy");
            ViewBag.SortDirection = HttpContext.Session.GetString("sortDirection");

            //place en session, l'état du dossier (clôturé ou non)
            var isClosedRequest = request.ClosedDate != null;
            HttpContext.Session.SetString("isClosedRequest", isClosedRequest.ToString());
            HttpContext.Session.SetInt32("IdRequest", id);

            //Récupére le questionnaire actif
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

        [HttpPost]
        public async Task<ActionResult> ChangeStatusRequest(int id, RequestViewModel request, string status)
        {
            //Récupère l'id de l'utilisateur ayant demandé la fermeture du dossier et le passe au requestViewmodel
            string? idUserClosedBy = status == "close" ? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value : null;
            request.IdUserClosedBy = status == "close" && idUserClosedBy!=null ? Int32.Parse(idUserClosedBy) : null;

            //Appel le service de fermeture du dossier
            await _requestService.ChangeStatusRequestAsync(id, request);

            var url = Url.Action("Details", "Request", new { id = id });
            return Redirect(url!);
        }
    }
}
