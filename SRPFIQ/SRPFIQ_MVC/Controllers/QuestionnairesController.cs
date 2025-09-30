using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System.Security.Claims;
using AutoMapper;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnairesController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionDisplayService _questionDisplayService;
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IMapper _mapper;
        public QuestionnairesController(IQuestionnaireService service, IQuestionDisplayService questionDisplayService, IQuestionnaireDataSource questionnaireDataSource, IQuestionnaireAnswerService questionnaireAnswerService, IMapper mapper)
        {
            _questionnaireService = service;
            _questionDisplayService = questionDisplayService;
            _questionnaireDataSource = questionnaireDataSource;
            _questionnaireAnswerService = questionnaireAnswerService;
            _mapper = mapper;
        }
        // GET: QuestionnairesController
        public async Task<IActionResult> Index()
        {
            var questionnairesDTO = await _questionnaireService.GetAllQuestionnaireDTOAsync();
            return View(questionnairesDTO);
        }
        // GET: Questionnaires/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Questionnaires/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Questionnaire.Questionnaires dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var created = await _questionnaireService.CreateAsync(dto);

                if (created == null)
                {
                    TempData["Error"] = "Impossible de créer le questionnaire.";
                    return View(dto);
                }

                TempData["Success"] = "Questionnaire créé avec succès !";
                return RedirectToAction("Index");
            }
            catch
            {
                TempData["Error"] = "Une erreur est survenue lors de la création du questionnaire.";
                return View(dto);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Activer(int id)
        {
            var result = await _questionnaireService.ActivateAsync(id);

            return RedirectToAction(nameof(Index)); 
        }
        public async Task<IActionResult> Supprimer(int id)
        {
            // Appelle le service MVC
            var result = await _questionnaireService.DeleteAsync(id);

            if (!result)
                return BadRequest("Impossible de supprimer : le questionnaire contient déjà des réponses.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Remplir(int id, int page = 1, int? questionnaireAnswerId = null)
        {
            if (id == 0) return BadRequest("L'ID de la demande est manquant.");

            int pageSize = 3;
            var questions = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questions == null) return NotFound("Aucun questionnaire actif.");

            var allQuestions = questions.Questions.ToList();
            int totalQuestions = allQuestions.Count;
            int totalPages = (int)Math.Ceiling((double)totalQuestions / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;
            var pagedQuestions = allQuestions.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            foreach (var question in pagedQuestions.Where(q => q.IdMainDataSource.HasValue))
                question.Options = await _questionnaireDataSource.GetOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            int qAnswerId = questionnaireAnswerId ?? await _questionnaireAnswerService.GetOrCreateQuestionnaireAnswerAsync(questions.ID, id, userId);

            ViewBag.QuestionnaireAnswerId = qAnswerId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalQuestions = totalQuestions;
            ViewBag.RequestId = id;

            var modelForView = new QuestionnaireDTO
            {
                ID = questions.ID,
                Name = questions.Name,
                Description = questions.Description,
                Questions = pagedQuestions
            };

            return View(modelForView);
        }
        [HttpPost]
        public async Task<IActionResult> Remplir(int questionnaireAnswerId, string action, Dictionary<int, string[]>? answers, int page, int requestId)
        {
            // mapping et sauvegarde
            var mappedAnswers = (answers ?? new Dictionary<int, string[]>())
                .SelectMany(kvp => kvp.Value
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => new UserReponseDTO
            {
                QuestionId = kvp.Key,
                Value = v
            })).ToList();

            await _questionnaireAnswerService.SavePageAsync(questionnaireAnswerId, mappedAnswers);

            if (action == "Suivant")
            {
                page++;
                return RedirectToAction("Remplir", new { id = requestId, page = page, questionnaireAnswerId = questionnaireAnswerId });
            }
            else if (action == "Précédent")
            {
                page--;
                return RedirectToAction("Remplir", new { id = requestId, page = page, questionnaireAnswerId = questionnaireAnswerId });
            }
            else if (action == "Soumettre")
            {
                await _questionnaireAnswerService.SubmitAsync(questionnaireAnswerId);
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction("Remplir", new { id = requestId, page = page, questionnaireAnswerId = questionnaireAnswerId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // id = questionnaireAnswerId
            var questionnaireAnswer = await _questionnaireAnswerService.GetWithResultsAsync(id);
            if (questionnaireAnswer == null)
                return NotFound();

            // Mapper l'entité questionnaire vers le DTO (incluant Questions)
            var questionnaireDto = _mapper.Map<QuestionnaireDTO>(questionnaireAnswer.Questionnaire);

            // Préparer les réponses existantes
            var existingAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.Value).ToArray()
                );


            // Passer dans la ViewBag ce qu’il faut pour la vue
            ViewBag.ExistingAnswers = existingAnswers;
            ViewBag.RequestId = questionnaireAnswer.Questionnaire.ID;  
            ViewBag.QuestionnaireAnswerId = questionnaireAnswer.QuestionnaireAnswer.ID;

            return View("Remplir", questionnaireDto); 
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int questionnaireAnswerId, Dictionary<int, string[]> answers, int requestId)
        {
            if (questionnaireAnswerId == 0) return BadRequest("L'ID de la réponse est manquant.");

            // Transformer les réponses
            var mappedAnswers = answers.SelectMany(kvp => kvp.Value.Select(v => new UserReponseDTO
            {
                QuestionId = kvp.Key,
                Value = v
            })).ToList();

            // Sauvegarder via le service
            await _questionnaireAnswerService.SavePageAsync(questionnaireAnswerId, mappedAnswers);

            await _questionnaireAnswerService.SubmitAsync(questionnaireAnswerId);

            // Redirection (par ex. liste des questionnaires)
            return RedirectToAction(nameof(Index));
        }


    }
}
