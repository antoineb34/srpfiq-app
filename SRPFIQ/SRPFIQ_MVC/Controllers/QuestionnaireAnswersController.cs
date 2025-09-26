using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnaireAnswersController : Controller
    {
        private readonly IQuestionnaireAnswerService _QuestionnaireAnswersService;
        private readonly IQuestionnaireService _questionnaireService;
        public QuestionnaireAnswersController(IQuestionnaireAnswerService questionnaireAnswersService, IQuestionnaireService questionnaireService)
        {
            _QuestionnaireAnswersService = questionnaireAnswersService ?? throw new ArgumentNullException(nameof(questionnaireAnswersService));
            _questionnaireService = questionnaireService;
        }

        // GET: QuestionnaireAnswersController
        public async Task<ActionResult>Index(int idRequest)
        {
            var QuestionnaireAnswersService = await _QuestionnaireAnswersService.GetAllByIdRequestAsync(idRequest);
            return View(QuestionnaireAnswersService);
        }

        // GET: QuestionnaireAnswersController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            // Récupérer le DTO complet avec questionnaire et réponses
            var questionnaireAnswerWithResults = await _QuestionnaireAnswersService.GetWithResultsAsync(id);
            if (questionnaireAnswerWithResults == null)
                return NotFound();

            // Récupérer le questionnaire lié avec ses questions et options
            var questionnaireDto = await _QuestionnaireAnswersService.GetWithResultsAsync(
                questionnaireAnswerWithResults.QuestionnaireAnswer.IdQuestionnaire
            );

            // Assigner le questionnaire au DTO complet
            //questionnaireAnswerWithResults.Questionnaire = questionnaireDto;

            // Passer le DTO complet à la vue
            return View(questionnaireAnswerWithResults);
        }

        // GET: QuestionnaireAnswersController/Create
        [HttpGet]
        public ActionResult Create(int idRequest)
        {
            HttpContext.Session.SetInt32("IdRequest", idRequest);
            return RedirectToAction("CreateClean");
        }

        [HttpGet]
        public ActionResult CreateClean()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;
            var model = new QuestionnaireAnswersViewModel { IdRequest = idRequest };
            return View("Create", model);
        }

        // POST: QuestionnaireAnswersController/Create
        [HttpPost]
        public async Task<ActionResult> Create(QuestionnaireAnswersViewModel questionnaireAnswer)
        {
            if (ModelState.IsValid)
            {
                await _QuestionnaireAnswersService.CreateAsync(questionnaireAnswer);
                HttpContext.Session.Remove("IdRequest");
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = questionnaireAnswer.IdRequest }, fragment: "interventions");
            }
           
            return View(questionnaireAnswer);
        }

        // GET: QuestionnaireAnswersController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questionnaireAnswer = await _QuestionnaireAnswersService.GetByIdAsync(id);
            if (questionnaireAnswer == null) return NotFound();
            return View(questionnaireAnswer);
        }

        // POST: QuestionnaireAnswersController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, QuestionnaireAnswersViewModel questionnaireAnswer)
        {
            if (ModelState.IsValid)
            {
                await _QuestionnaireAnswersService.UpdateAsync(id, questionnaireAnswer);

                return RedirectToAction(nameof(Edit));
            }
            return View(questionnaireAnswer);
        }

        // GET: QuestionnaireAnswersController/Delete/5
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questionnaireAnswer = await _QuestionnaireAnswersService.GetByIdAsync(id);
            if (questionnaireAnswer == null) return NotFound();
            return View(questionnaireAnswer);
        }

        // POST: QuestionnaireAnswersController/Delete/5
        [HttpPost]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var questionnaireAnswer = await _QuestionnaireAnswersService.GetByIdAsync(id);
            return RedirectToAction(nameof(Index), "QuestionnaireAnswers");
        }
    }
}
