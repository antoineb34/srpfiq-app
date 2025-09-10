using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Interfaces;

using System;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnairesController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        public QuestionnairesController(IQuestionnaireService service)
        {
            _questionnaireService = service;
        }
        // GET: QuestionnairesController
        public async Task<IActionResult> Index()
        {
            var questionnairesDTO = await _questionnaireService.GetAllQuestionnaireDTOAsync();
            return View(questionnairesDTO);
        }
        [HttpPost]
        public async Task<IActionResult> Activer(int id)
        {
            var result = await _questionnaireService.ActivateAsync(id);

            return RedirectToAction(nameof(Index)); // retour à la liste
        }
        [HttpPost]
        public async Task<IActionResult> Supprimer(int id)
        {
            // Appelle le service MVC
            var result = await _questionnaireService.DeleteAsync(id);

            if (!result)
                return BadRequest("Impossible de supprimer : le questionnaire contient déjà des réponses.");

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Remplir(int requestId, int page = 1)
        {
            var viewModel = await _questionnaireService.GetQuestionnairePageAsync(requestId, page);
            return View(viewModel);
        }
        // GET: QuestionnairesController/Create
        public IActionResult Create(QuestionnaireViewModel model, string action)
        {
            _questionnaireService.SaveAnswersAsync(model);

            if (action == "Suivant")
                return RedirectToAction("Remplir", new { requestId = model.IdRequest, page = model.PageNumber + 1 });
            if (action == "Précédent")
                return RedirectToAction("Remplir", new { requestId = model.IdRequest, page = model.PageNumber - 1 });

            return RedirectToAction("Confirmation");
        }
    }
}
