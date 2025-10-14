using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.DTOs.Questionnaire;
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "1, 5")]
    public class QuestionnairesController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IMapper _mapper;
        public QuestionnairesController(IQuestionnaireService service,IQuestionnaireDataSource questionnaireDataSource, IQuestionnaireAnswerService questionnaireAnswerService, IMapper mapper)
        {
            _questionnaireService = service;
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
        public async Task<IActionResult> Remplir(int id)
        {
            if (id == 0) return BadRequest("L'ID de la demande est manquant.");

            var questionnaire = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questionnaire == null) return NotFound("Aucun questionnaire actif.");

            // Récupérer uniquement les 3 premières questions (page 1)
            int pageSize = 3;
            var firstPageQuestions = questionnaire.Questions.Take(pageSize).ToList();

            // Charger les options pour les questions qui ont une source de données
            foreach (var question in firstPageQuestions.Where(q => q.IdMainDataSource.HasValue))
                question.Options = await _questionnaireDataSource.GetActiveOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);

            ViewBag.RequestId = id;
            ViewBag.TotalQuestions = questionnaire.Questions.Count();

            var modelForView = new QuestionnaireDTO
            {
                ID = questionnaire.ID,
                Name = questionnaire.Name,
                Description = questionnaire.Description,
                Questions = firstPageQuestions
            };

            return View(modelForView);
        }

        [HttpPost]
        public async Task<IActionResult> Remplir(int requestId, Dictionary<int, string[]>? answers)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var questionnaire = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questionnaire == null) return NotFound("Aucun questionnaire actif.");

            // Créer le QuestionnaireAnswer
            int questionnaireAnswerId = await _questionnaireAnswerService.GetOrCreateQuestionnaireAnswerAsync(
                questionnaire.ID, requestId, userId);

            // Mapper et sauvegarder les réponses de la page 1
            var mappedAnswers = (answers ?? new Dictionary<int, string[]>())
                .SelectMany(kvp => kvp.Value
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => new UserReponseDTO
                {
                    QuestionId = kvp.Key,
                    Value = v
                })).ToList();

            await _questionnaireAnswerService.SavePageAsync(questionnaireAnswerId, mappedAnswers);

            // Rediriger vers Edit page 2
            return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = 2 });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, int page = 2)
        {
            // id = questionnaireAnswerId
            var questionnaireAnswer = await _questionnaireAnswerService.GetWithResultsAsync(id);
            if (questionnaireAnswer == null) return NotFound();

            var questionnaireDto = _mapper.Map<QuestionnaireDTO>(questionnaireAnswer.Questionnaire);

            int pageSize = 3;
            var allQuestions = questionnaireDto.Questions.ToList();
            int totalQuestions = allQuestions.Count;
            int totalPages = (int)Math.Ceiling((double)totalQuestions / pageSize);

            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var pagedQuestions = allQuestions.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Charger les options pour les questions avec source de données
            foreach (var question in pagedQuestions.Where(q => q.IdMainDataSource.HasValue))
                question.Options = await _questionnaireDataSource.GetActiveOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);

            // Préparer les réponses existantes
            var existingValueAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.Value).ToArray()
                );

            var existingListValuesAnswers = questionnaireAnswer.Answers
               .GroupBy(r => r.QuestionId)
               .ToDictionary(
                   g => g.Key,
                   g => g.Select(r => r.Values).ToArray()
               ); 
            
            var existingCompositeValuesAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.CompositeValues).ToArray()
                );

            ViewBag.ExistingValueAnswers = existingValueAnswers;
            ViewBag.ExistingListValuesAnswers = existingListValuesAnswers;
            ViewBag.ExistingCompositeValuesAnswers = existingCompositeValuesAnswers;
            ViewBag.RequestId = questionnaireAnswer.QuestionnaireAnswer.IdRequest;
            ViewBag.QuestionnaireAnswerId = questionnaireAnswer.QuestionnaireAnswer.ID;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalQuestions = totalQuestions;

            questionnaireDto.Questions = pagedQuestions;

            return View(questionnaireDto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int questionnaireAnswerId, string action, Dictionary<int, string[]>? answers, int page, int requestId)
        {
            // Mapper et sauvegarder les réponses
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
                return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = page });
            }
            else if (action == "Précédent")
            {
                page--;
                return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = page });
            }
            else if (action == "Soumettre")
            {
                await _questionnaireAnswerService.SubmitAsync(questionnaireAnswerId);
                return RedirectToAction(nameof(Index), "Request");
            }

            return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = page });
        }
    }
}
