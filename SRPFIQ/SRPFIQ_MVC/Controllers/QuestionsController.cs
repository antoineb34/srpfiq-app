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
        // GET: Questions/ManageQuestion/5
        public async Task<IActionResult> ManageQuestion(int id)
        {
            if (id <= 0)
                return BadRequest("ID de question invalide.");

            var question = await _questionService.GetByIdAsync(id);
            if (question == null)
                return NotFound();

            var vm = new QuestionManageVM
            {
                ID = question.ID,
                IdQuestionnaire = question.IdQuestionnaire,
                Title = question.Title,
                ShortTitle = question.ShortTitle,
                Instructions = question.Instructions,
                IdMainDataType = (Models.Questionnaire.MainDataType)question.IdMainDataType,
                IdSubDataType = question.IdSubDataType.HasValue
                    ? (Models.Questionnaire.MainDataType?)question.IdSubDataType.Value
                    : null,
                IdMainDataSource = question.IdMainDataSource,
                IdSubDataSource = question.IdSubDataSource,
                Active = question.Active,

                // MainDataTypes pour le dropdown Type principal
                MainDataTypes = Enum.GetValues(typeof(Models.Questionnaire.MainDataType))
                                    .Cast<Models.Questionnaire.MainDataType>()
                                    .Select(e => new SelectListItem
                                    {
                                        Value = ((int)e).ToString(),
                                        Text = e.ToString(),
                                        //Selected = ((int)e) == question.IdMainDataType
                                    })
                                    .ToList(),

                // SubDataTypes pour le dropdown Sous-type (Tableau composé)
                SubDataTypes = new List<SelectListItem>
        {
            //new SelectListItem { Value = "2", Text = "Radio Bouton", Selected = question.IdSubDataType == 2 },
            //new SelectListItem { Value = "3", Text = "Case à cocher", Selected = question.IdSubDataType == 3 }
        }
            };

            // Récupération des sources de données actives et mapping vers SelectListItem
            var dataSources = await _questionService.GetActiveDataSourcesAsync();
            vm.MainDataSources = dataSources
                .Select(ds => new SelectListItem
                {
                    Value = ds.ID.ToString(),
                    Text = ds.Name,
                    Selected = ds.ID == question.IdMainDataSource
                })
                .ToList();

            vm.SubDataSources = dataSources
                .Select(ds => new SelectListItem
                {
                    Value = ds.ID.ToString(),
                    Text = ds.Name,
                    Selected = ds.ID == question.IdSubDataSource
                })
                .ToList();

            return View(vm);
        }


        // POST: Questions/ManageQuestion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageQuestion(QuestionManageVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var updated = await _questionService.UpdateAsync(vm);
            if (!updated)
            {
                TempData["Error"] = "Impossible de mettre à jour la question.";
                return View(vm);
            }

            TempData["Success"] = "Question mise à jour avec succès !";
            return RedirectToAction("Manage", new { id = vm.ID });
        }

    }
}
