using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Services
{
    public class QuestionnaireService : IQuestionnaireService
    {
        private readonly IApiClientService _apiClient;
        private const string _questionnaireApiUrl = "api/Questionnaires/";

        public QuestionnaireService(IApiClientService apiClient) 
        {
            _apiClient = apiClient;
        }

        public async Task<Questionnaires> CreateAsync(Questionnaires resource)
        {
           return await _apiClient.PostAsync< Questionnaires, Questionnaires>($"{_questionnaireApiUrl}", resource);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _apiClient.DeleteAsync($"api/Questionnaires/{id}");
                return true; 
            }
            catch
            {
                return false; 
            }
        }

        public async Task<List<Questionnaires>> GetAllAsync()
        {
            var response = await _apiClient.GetAsync<List<Questionnaires>>($"{_questionnaireApiUrl}");
            return response;
        }
        public async Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync()
        {
            var response = await _apiClient.GetAsync<List<QuestionnaireDTO>>($"{_questionnaireApiUrl}");
            return response;
        }

        public async Task<Questionnaires?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<Questionnaires>($"{_questionnaireApiUrl}/{id}");
        }

        public async Task<Questionnaires> UpdateAsync(int id, Questionnaires resource)
        {
            return await _apiClient.PutAsync<Questionnaires, Questionnaires>($"{_questionnaireApiUrl}/{id}", resource);
        }

        public async Task<QuestionnaireViewModel> GetQuestionnairePageAsync(int requestId, int page)
        {
            var questionnaire = await GetActiveQuestionnaireAsync();
            if (questionnaire == null)
                throw new Exception("Aucun questionnaire actif trouvé.");

            var allQuestions = await _apiClient.GetAsync < List < QuestionnaireQuestions >> ($"api/QuestionnaireQuestions/questionnaire/{questionnaire.ID}");

            if (allQuestions == null)
                allQuestions = new();

            // Pagination simple (1-3 questions par page selon ton design)
            int pageSize = 3;
            var questionsForPage = allQuestions
                .Where(q => q.Active)
                .OrderBy(q => q.Order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pour chaque question avec source de données, on doit charger les options
            foreach (var question in questionsForPage)
            {
                if (question.IdMainDataSource.HasValue)
                {
                    var options = await _apiClient.GetAsync<List<QuestionnaireDataSourceOptions>>($"api/QuestionnaireDataSources/{question.IdMainDataSource}/options");
                    question.Options = options?.Where(o => o.Active).ToList() ?? new();
                }
            }

            return new QuestionnaireViewModel
            {
                IdRequest = requestId,
                PageNumber = page,
                TotalPages = 3,
                Questions = questionsForPage
            };
        }

        public async Task SaveAnswersAsync(QuestionnaireViewModel viewModel)
        {
 // Création ou récupération d'une entité QuestionnaireAnswers
    var answerMetadata = new
    {
        IdQuestionnaire = (await GetActiveQuestionnaireAsync())?.ID ?? 0,
        IdRequest = viewModel.IdRequest,
        IdUser = viewModel.IdUser,
        IdStatus = viewModel.PageNumber == viewModel.TotalPages ? 2 : 1 // Terminé ou en cours
    };

    //var metaResponse = await _apiClient.PostAsync<QuestionnaireViewModel, QuestionnaireViewModel>("api/QuestionnaireAnswers", answerMetadata);

   // var savedMeta = await metaResponse.Content.ReadFromJsonAsync<QuestionnaireAnswersViewModel>();
  //  if (savedMeta == null)
//throw new Exception("Impossible de sauvegarder le questionnaire.");

    // Sauvegarde des réponses individuelles
    foreach (var entry in viewModel.Answers)
    {
        //var result = new
        //{
        //    IdQuestionnaireAnswer = savedMeta.ID,
        //    IdQuestion = entry.Key,
        //    Value = entry.Value
        //};

        //var resultResponse = await _apiClient.PostAsync<QuestionnaireAnswersViewModel, QuestionnaireAnswersViewModel>("api/QuestionnaireAnswerResults", result);
    }        }

        public Task<int> GetTotalPagesAsync()
        {
            return Task.FromResult(3);
        }

        public async Task<Questionnaires?> GetActiveQuestionnaireAsync()
        {
            return await _apiClient.GetAsync<Questionnaires>($"{_questionnaireApiUrl}active");
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var response = await _apiClient.PostAsync<object, bool>($"{_questionnaireApiUrl.TrimEnd('/')}/{id}/activer", null);
            return response;
        }
    }
}
