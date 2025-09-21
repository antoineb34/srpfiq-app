using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Interfaces;

using System;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;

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
        // GET: Questionnaires/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Questionnaires/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Questionnaires dto)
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

        //public async Task<IActionResult> Remplir(int requestId, int page = 1)
        //{
        //    var viewModel = await _questionnaireService.GetQuestionnairePageAsync(requestId, page);
        //    return View(viewModel);
        //}
    }
}
