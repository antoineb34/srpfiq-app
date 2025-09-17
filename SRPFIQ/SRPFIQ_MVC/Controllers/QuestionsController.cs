using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionService _questionService;
        public QuestionsController( IQuestionService questionService)
        {
            _questionService = questionService;
        }
        // GET: Questions/Create?questionnaireId=1
        public IActionResult Create(int questionnaireId)
        {
            var dto = new QuestionsDTO
            {
                IdQuestionnaire = questionnaireId
            };
            ViewData["IdQuestionnaire"] = questionnaireId;
            return View(dto);
        }

        // POST: Questions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionsDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                ViewData["TypeName"] = dto.TypeName;
                var created = await _questionService.CreateAsync(dto);

                if (created == null)
                {
                    TempData["Error"] = "Impossible de créer la question.";
                    return View(dto);
                }
                TempData["Success"] = "Question créée avec succès !";
                return RedirectToAction("Manage", "Questions", new { id = dto.IdQuestionnaire });
            }
            catch
            {
                TempData["Error"] = "Une erreur est survenue lors de la création de la question.";
                return View(dto);
            }
        }

        public async Task<IActionResult> Manage(int id)
        {
            if (id <= 0)
                return BadRequest("ID du questionnaire invalide");
            var questions = await _questionService.GetQuestionsByQuestionnaireIdAsync(id);
            questions ??= new List<QuestionsDTO>();

            ViewData["QuestionnaireId"] = id;
            return View(questions);
        }

        [HttpPost]
        public async Task<IActionResult> Monter(int id, int questionnaireId)
        {
            var success = await _questionService.MoveUpAsync(id);
            return RedirectToAction("Manage", new { id = questionnaireId });

        }

        [HttpPost]
        public async Task<IActionResult> Descendre(int id, int questionnaireId)
        {
            var success = await _questionService.MoveDownAsync(id);
            return RedirectToAction("Manage", new { id = questionnaireId });

        }
        public async Task<IActionResult> Supprimer(int id)
        {
            var result = await _questionService.DeleteAsync(id);

            if (!result)
                return BadRequest("Impossible de supprimer : le questionnaire contient déjà des réponses.");

            return RedirectToAction("Index", "Questionnaires");
        }
    }
}
