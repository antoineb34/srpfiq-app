using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionService _questionService;
        private readonly IQuestionnaireDataSource _dataSourceService;

        public QuestionsController( IQuestionService questionService, IQuestionnaireDataSource dataSourceService)
        {
            _questionService = questionService;
            _dataSourceService = dataSourceService;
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
        // GET: Questions/ManageQuestion/5
        public async Task<IActionResult> ManageQuestion()
        {
            var model = new QuestionManageVM();
            model.DataSources = await GetDataSourcesAsync();
            return View(model);
        }
        // POST: Questions/ManageQuestion
        [HttpPost]
        public async Task<IActionResult> ManageQuestion(QuestionManageVM model)
        {
            if (string.IsNullOrWhiteSpace(model.TitreCourt))
                model.TitreCourt = model.Titre;

            if (!ModelState.IsValid)
            {
                model.DataSources = await GetDataSourcesAsync(model.DataSourceId);
                return View(model);
            }

            await _questionService.UpdateAsync(model);
            return RedirectToAction("Index");
        }

        private async Task<List<SelectListItem>> GetDataSourcesAsync(int? currentId = null)
        {
            var dataSources = await _dataSourceService.GetAllQuestionnaireDataSource();

            return dataSources
                .Where(ds => ds.Active || ds.ID == currentId)
                .Select(ds => new SelectListItem
                {
                    Value = ds.ID.ToString(),
                    Text = ds.Name + (ds.Active ? "" : " (inactif)"),
                    Selected = currentId.HasValue && ds.ID == currentId
                })
                .ToList();
        }

    }
}
