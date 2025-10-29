using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Questionnaire;
using System.Security.Claims;
using static SRPFIQ_MVC.Services.Requests.RequestService;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnaireEvaluationController : Controller
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IRequestService _requestService;
        private readonly IMapper _mapper;

        public QuestionnaireEvaluationController(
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

        // GET: QuestionnaireEvaluation/Create
        [HttpGet]
        public async Task<IActionResult> Create(int id)
        {
            if (id == 0) return RedirectToAction("404", "Error");

            var questionnaire = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questionnaire == null) return RedirectToAction("404", "Error");

            var evaluation = await _questionnaireAnswerService.GetAllByIdRequestAsync(id);
            if (evaluation != null)
                return RedirectToAction("AccessDenied", "Error");

            var access = await _requestService.RequestAccessManagement(_requestService, id, User, "edit");

            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");
            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");

            int pageSize = 3;
            var firstPageQuestions = questionnaire.Questions.Take(pageSize).ToList();

            foreach (var question in firstPageQuestions.Where(q => q.IdMainDataSource.HasValue))
                question.Options = await _questionnaireDataSource.GetActiveOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);

            ViewBag.RequestId = id;
            ViewBag.FolioNumber = (await _requestService.GetByIdAsync(id))?.FolioNumber;
            ViewBag.TotalQuestions = questionnaire.Questions.Count();

            var modelForView = new QuestionnaireDTO
            {
                ID = questionnaire.ID,
                Name = questionnaire.Name,
                Description = questionnaire.Description,
                Questions = firstPageQuestions
            };

            return View(modelForView);
        }

        // POST: QuestionnaireEvaluation/Create
        [HttpPost]
        public async Task<IActionResult> Create(int requestId, Dictionary<int, string[]>? answers)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var questionnaire = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questionnaire == null) return NotFound("Aucun questionnaire actif.");

            int questionnaireAnswerId = await _questionnaireAnswerService.GetOrCreateQuestionnaireAnswerAsync(
                questionnaire.ID, requestId, userId);

            var mappedAnswers = MapAnswers(questionnaire, answers);
            await _questionnaireAnswerService.SavePageAsync(questionnaireAnswerId, mappedAnswers);

            return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = 2 });
        }


        // GET: QuestionnaireEvaluation/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id, int page = 1)
        {
            var questionnaireAnswer = await _questionnaireAnswerService.GetWithResultsAsync(id);
            var requestId = questionnaireAnswer.QuestionnaireAnswer.IdRequest;

            if (questionnaireAnswer == null) return RedirectToAction("404", "Error");

            var access = await _requestService.RequestAccessManagement(_requestService, requestId, User, "edit");

            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");
            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");
            if (access == AccessCheckCode.RedirectAction)
                return RedirectToAction("Details", "QuestionnaireAnswers", new { id });

            var questionnaireDto = _mapper.Map<QuestionnaireDTO>(questionnaireAnswer.Questionnaire);
            // Filtrer les questions actives pour la pagination
            var allQuestions = questionnaireDto.Questions
                .Where(q => q.Active)
                .ToList();
            int pageSize = 3;
            int totalQuestions = allQuestions.Count;
            int totalPages = (int)Math.Ceiling((double)totalQuestions / pageSize);

            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var pagedQuestions = allQuestions.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            foreach (var question in pagedQuestions.Where(q => q.IdMainDataSource.HasValue))
                question.Options = await _questionnaireDataSource.GetActiveOptionsByDataSourceIdAsync(question.IdMainDataSource.Value);

            // Préparer les réponses existantes
            var existingValueAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.Value).ToArray()
                );

            var existingListValuesAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                   g => g.Select(r => r.Values).ToArray()
                );

            var existingCompositeValuesAnswers = questionnaireAnswer.Answers
                .GroupBy(r => r.QuestionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.CompositeValues).ToArray()
                );

            ViewBag.ExistingValueAnswers = existingValueAnswers;
            ViewBag.ExistingListValuesAnswers = existingListValuesAnswers;
            ViewBag.ExistingCompositeValuesAnswers = existingCompositeValuesAnswers;

            ViewBag.RequestId = requestId;
            ViewBag.FolioNumber = (await _requestService.GetByIdAsync(requestId))?.FolioNumber;
            ViewBag.QuestionnaireAnswerId = questionnaireAnswer.QuestionnaireAnswer.ID;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalQuestions = totalQuestions;

            questionnaireDto.Questions = pagedQuestions;
            return View(questionnaireDto);
        }

        // POST: QuestionnaireEvaluation/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(int questionnaireAnswerId, string action, Dictionary<int, string[]>? answers, int page, int requestId)
        {
            var questionnaire = await _questionnaireService.GetActiveWithQuestionsAsync();
            if (questionnaire == null)
                return NotFound("Aucun questionnaire actif.");

            var mappedAnswers = MapAnswers(questionnaire, answers);
            await _questionnaireAnswerService.SavePageAsync(questionnaireAnswerId, mappedAnswers);

            if (action == "Suivant") return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = page + 1 });
            if (action == "Précédent") return RedirectToAction("Edit", new { id = questionnaireAnswerId, page = page - 1 });
            if (action == "Soumettre")
            {
                await _questionnaireAnswerService.SubmitAsync(questionnaireAnswerId);
                return RedirectToAction("Details", "Request", new { id = requestId }, fragment: "questionnaireAnswer");
            }

            return RedirectToAction("Edit", new { id = questionnaireAnswerId, page });
        }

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
