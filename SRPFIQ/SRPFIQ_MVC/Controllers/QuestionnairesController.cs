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
        public ActionResult Index()
        {
            return View();
        }

        // GET: QuestionnairesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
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

        // POST: QuestionnairesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: QuestionnairesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: QuestionnairesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: QuestionnairesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: QuestionnairesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
