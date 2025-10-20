using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.DTOs.Questionnaire;
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Interfaces.Requests;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "1, 5")]
    public class QuestionnairesController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IRequestService _requestService;
        private readonly IMapper _mapper;

        public QuestionnairesController(
            IQuestionnaireService service,
            IQuestionnaireDataSource questionnaireDataSource,
            IQuestionnaireAnswerService questionnaireAnswerService,
            IRequestService requestService,
            IMapper mapper)
        {
            _questionnaireService = service;
            _questionnaireDataSource = questionnaireDataSource;
            _questionnaireAnswerService = questionnaireAnswerService;
            _requestService = requestService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var questionnairesDTO = await _questionnaireService.GetAllQuestionnaireDTOAsync();
            return View(questionnairesDTO);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionnaireDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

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
            await _questionnaireService.ActivateAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Supprimer(int id)
        {
            var result = await _questionnaireService.DeleteAsync(id);
            if (!result)
                return BadRequest("Impossible de supprimer : le questionnaire contient déjà des réponses.");
            return RedirectToAction(nameof(Index));
        }

        
        //MAPPING LOGIQUE COMMUNE
        private List<UserReponseDTO> MapAnswers(QuestionnaireDTO questionnaire, Dictionary<int, string[]>? answers)
        {
            var mappedAnswers = new List<UserReponseDTO>();

            foreach (var kvp in answers ?? new Dictionary<int, string[]>())
            {
                var question = questionnaire.Questions.FirstOrDefault(q => q.ID == kvp.Key);
                if (question == null) continue;

                var values = kvp.Value?.Where(v => !string.IsNullOrWhiteSpace(v)).ToList() ?? new();

                // CompositeTable
                if (question.IdMainDataType == MainDataType.CompositeTable)
                {
                    var compositeList = new List<CompositeAnswerDTO>();

                    // Identifier chaque trio dynamiquement
                    for (int i = 0; i < values.Count;)
                    {
                        string baseValue = values[i];
                        bool nomme = false;
                        bool comble = false;

                        // Chercher les options suivantes sans dépendre d’un ordre strict
                        var subset = values.Skip(i).Take(2).ToList();

                        if (subset.Contains("Nommé")) nomme = true;
                        if (subset.Contains("Comblé")) comble = true;

                        // Ignorer les flags pour la valeur principale
                        string? effectiveValue = subset.FirstOrDefault(v =>
                            v != "Nommé" && v != "Comblé");

                        if (!string.IsNullOrEmpty(effectiveValue))
                        {
                            compositeList.Add(new CompositeAnswerDTO
                            {
                                Value = effectiveValue,
                                Nomme = nomme,
                                Comble = comble
                            });
                        }

                        i += subset.Count;
                    }

                    mappedAnswers.Add(new UserReponseDTO
                    {
                        QuestionId = kvp.Key,
                        CompositeValues = compositeList
                    });
                }
                // CheckBox ou MultiSelectList
                else if (question.IdMainDataType == MainDataType.CheckBox
                    || question.IdMainDataType == MainDataType.MultiSelectList
                    || question.IdMainDataType == MainDataType.MultiTextFieldInt)
                {
                    mappedAnswers.Add(new UserReponseDTO
                    {
                        QuestionId = kvp.Key,
                        Values = values.Select(v => new AnswerValueDTO { Value = v }).ToList()
                    });
                }
                // Réponse simple (TextField, RadioButton, DropdownList)
                else
                {
                    foreach (var val in values)
                    {
                        mappedAnswers.Add(new UserReponseDTO
                        {
                            QuestionId = kvp.Key,
                            Value = val
                        });
                    }
                }
            }

            return mappedAnswers;
        }
    }
}
