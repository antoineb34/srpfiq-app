using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Services;
using System.ComponentModel;
using System.Reflection;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "1,5")]
    public class QuestionsController : Controller
    {
        private readonly IQuestionService _questionService;
        private readonly IQuestionnaireDataSource _dataSourceService;

        public QuestionsController(IQuestionService questionService, IQuestionnaireDataSource dataSourceService)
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
            ViewBag.TypeList = new SelectList(GetEnumDescriptions<MainDataType>(), "Value", "Description");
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
                dto.IdMainDataType = (MainDataType?)(int)dto.Type.Value;

                var created = await _questionService.CreateAsync(dto);

                //TempData["Toast.Message"] = created != null
                // ? $"La question « {dto.Name} » a été crée"
                // : $"La question « {dto.Name} » n'a pas pu être crée.";
                //TempData["Toast.Type"] = created != null ? "success" : "danger";
                return RedirectToAction("ManageQuestion", "Questions", new {id = created.ID, questionnaireId = dto.IdQuestionnaire });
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
        public async Task<IActionResult> Supprimer(int id, int questionnaireId)
        {
            var result = await _questionService.DeleteAsync(id);

            if (!result)
                return BadRequest("Impossible de supprimer : le questionnaire contient déjà des réponses.");

            TempData["Toast.Message"] = result
                 ? $"La question # {id}  a été supprimée"
                 : $"La question # {id} n'a pas pu être supprimée.";
            TempData["Toast.Type"] = result ? "success" : "danger";

            return RedirectToAction("Manage", new { id = questionnaireId });
        }

        [HttpGet]
        public async Task<IActionResult> ManageQuestion(int id, int questionnaireId)
        {
            // Récupérer la question existante
            var question = await _questionService.GetByIdAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var model = new QuestionManageVM
            {
                ID = question.ID,
                IdQuestionnaire = questionnaireId,
                Nom = question.Name,
                Titre = question.Title,
                Active = question.Active,
                TitreCourt = question.ShortTitle,
                Instructions = question.Instructions,
                Type = ConvertMainDataTypeToString((int)question.IdMainDataType),
                SousType = question.IdSubDataType.HasValue
                    ? ConvertSubDataTypeToString((int)question.IdSubDataType.Value)
                    : null,
                DataSourceId = question.IdMainDataSource,
                SousDataSourceId = question.IdSubDataSource,
                IdMainDataType = (int)question.IdMainDataType.Value
            };

            model.DataSources = await GetDataSourcesAsync(model.DataSourceId);
            return View(model);
        }

        // Méthode helper pour convertir IdMainDataType en string pour la vue
        private string ConvertMainDataTypeToString(int idMainDataType)
        {
            return idMainDataType switch
            {
                1 => "Texte",
                2 => "Radio",
                3 => "Checkbox",
                4 => "Liste",
                5 => "MultiListe",
                6 => "Tableau",
                7 => "MultiTexte",
                _ => "Texte"
            };
        }

        // Méthode helper pour convertir IdSubDataType en string pour la vue
        private string ConvertSubDataTypeToString(int? idSubDataType)
        {
            if (!idSubDataType.HasValue) return null;

            return idSubDataType.Value switch
            {
                2 => "Radio",
                3 => "Checkbox",
                _ => null
            };
        }

        [HttpPost]
        public async Task<IActionResult> ManageQuestion(QuestionManageVM model)
        {
            model.IdMainDataType = ConvertStringToMainDataType(model.Type);
            model.IdSubDataType = ConvertStringToSubDataType(model.SousType);

            if (string.IsNullOrWhiteSpace(model.TitreCourt))
                model.TitreCourt = model.Titre;
            model.DataSources = await GetDataSourcesAsync(model.DataSourceId);
            if (model.IdMainDataType != 6)
            {
                model.IdSubDataType = null;
                model.SousDataSourceId = null;
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var result = await _questionService.UpdateAsync(model);

                TempData["Toast.Message"] = $"La question « {model.Nom} » a été modifiée";
                TempData["Toast.Type"] = "success";
            }
            catch (Exception)
            {
                TempData["Toast.Message"] = $"La question « {model.Nom} » n'a pas été modifiée";
                TempData["Toast.Type"] = "danger";

                return View(model);
            }
            return RedirectToAction("Manage", new { id = model.IdQuestionnaire });
        }

        // Méthode helper pour convertir string en IdMainDataType
        private int ConvertStringToMainDataType(string type)
        {
            return type switch
            {
                "Texte" => 1,
                "Radio" => 2,
                "Checkbox" => 3,
                "Liste" => 4,
                "MultiListe" => 5,
                "Tableau" => 6,
                "MultiTexte" => 7,
                _ => 1
            };
        }

        // Méthode helper pour convertir string en IdSubDataType
        private int? ConvertStringToSubDataType(string sousType)
        {
            if (string.IsNullOrEmpty(sousType)) return null;

            return sousType switch
            {
                "Radio" => 2,
                "Checkbox" => 3,
                _ => null
            };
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(int id, int questionnaireId)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var success = await _questionService.DesactiverAsync(id);

            TempData["Toast.Message"] = success
                ? $"La question # {id} # a été désactivée"
                : $"La question # {id} # n'a pas pu être désactivée.";
            TempData["Toast.Type"] = success ? "success" : "danger";
            return RedirectToAction("Manage", new { id = questionnaireId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(int id, int questionnaireId)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var success = await _questionService.ActiverAsync(id);

            TempData["Toast.Message"] = success
                ? $"La question # {id} # a été activée"
                : $"La question # {id} # n'a pas pu être activée.";
            TempData["Toast.Type"] = success ? "success" : "danger";

            return RedirectToAction("Manage", new { id = questionnaireId });
        }

        // Méthode utilitaire pour récupérer les descriptions d'un enum
        private static List<object> GetEnumDescriptions<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e => new
                {
                    Value = e, // la valeur envoyée au serveur
                    Description = GetEnumDescription(e) // le texte affiché
                })
                .ToList<object>();
        }

        private static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute?.Description ?? value.ToString();
        }
    }
}
