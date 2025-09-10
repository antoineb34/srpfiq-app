using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_MVC.Interfaces;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionService _questionService;
        public QuestionsController( IQuestionService questionService)
        {
            _questionService = questionService;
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
    }
}
