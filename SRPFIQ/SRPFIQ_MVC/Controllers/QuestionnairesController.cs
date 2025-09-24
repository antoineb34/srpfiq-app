using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Interfaces;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnairesController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionDisplayService _questionDisplayService;
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        public QuestionnairesController(IQuestionnaireService service, IQuestionDisplayService questionDisplayService, IQuestionnaireDataSource questionnaireDataSource)
        {
            _questionnaireService = service;
            _questionDisplayService = questionDisplayService;
            _questionnaireDataSource = questionnaireDataSource;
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
        public async Task<IActionResult> Remplir()
        {
            var questions = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questions == null)
                return NotFound("Aucun questionnaire actif.");
            // Boucle sur les questions qui ont un IdMainDataSource
            foreach (var question in questions.Questions.Where(q => q.IdMainDataSource.HasValue))
            {
                question.Options = await _questionnaireDataSource
                                       .GetOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);
            }

            return View(questions);
        }
    }
}
