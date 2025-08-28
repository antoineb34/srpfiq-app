using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Services
{
    public class QuestionnaireService : IQuestionnaireService
    {
        private readonly HttpClient _httpClient;
        private const string _questionnaireApiUrl = "api/Questionnaires/";

        public QuestionnaireService(HttpClient httpClient) 
        { 
            _httpClient = httpClient;
        }
        public async Task<Questionnaires> CreateAsync(Questionnaires resource)
        {
            var response = await _httpClient.PostAsJsonAsync(_questionnaireApiUrl, resource);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Questionnaires>();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_questionnaireApiUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Questionnaires>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_questionnaireApiUrl);

            if (response.IsSuccessStatusCode)
            {
                var questionnaires = await response.Content.ReadFromJsonAsync<List<Questionnaires>>();
                return questionnaires ?? new List<Questionnaires>();
            }

            throw new Exception("Erreur lors de la récupération des questionnaires.");
        }

        public async Task<Questionnaires?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_questionnaireApiUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Questionnaires>();
            }

            return null;
        }

        public async Task<Questionnaires> UpdateAsync(int id, Questionnaires resource)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_questionnaireApiUrl}/{id}", resource);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Questionnaires>();
        }

        public async Task<QuestionnaireModelView> GetQuestionnairePageAsync(int requestId, int page)
        {
            var questionnaire = await GetActiveQuestionnaireAsync();
            if (questionnaire == null)
                throw new Exception("Aucun questionnaire actif trouvé.");

            var response = await _httpClient.GetAsync($"api/QuestionnaireQuestions/questionnaire/{questionnaire.ID}");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Erreur lors de la récupération des questions.");

            var allQuestions = await response.Content.ReadFromJsonAsync<List<QuestionnaireQuestions>>();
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
                    var optResponse = await _httpClient.GetAsync($"api/QuestionnaireDataSources/{question.IdMainDataSource}/options");
                    if (optResponse.IsSuccessStatusCode)
                    {
                        var options = await optResponse.Content.ReadFromJsonAsync<List<QuestionnaireDataSourceOptions>>();
                        question.Options = options?.Where(o => o.Active).ToList() ?? new();
                    }
                }
            }

            return new QuestionnaireModelView
            {
                IdRequest = requestId,
                PageNumber = page,
                TotalPages = 3,
                Questions = questionsForPage
            };
        }

        public async Task SaveAnswersAsync(QuestionnaireModelView viewModel)
        {
 // Création ou récupération d'une entité QuestionnaireAnswers
    var answerMetadata = new
    {
        IdQuestionnaire = (await GetActiveQuestionnaireAsync())?.ID ?? 0,
        IdRequest = viewModel.IdRequest,
        IdUser = viewModel.IdUser,
        IdStatus = viewModel.PageNumber == viewModel.TotalPages ? 2 : 1 // Terminé ou en cours
    };

    var metaResponse = await _httpClient.PostAsJsonAsync("api/QuestionnaireAnswers", answerMetadata);
    metaResponse.EnsureSuccessStatusCode();

    var savedMeta = await metaResponse.Content.ReadFromJsonAsync<QuestionnaireAnswersViewModel>();
    if (savedMeta == null)
        throw new Exception("Impossible de sauvegarder le questionnaire.");

    // Sauvegarde des réponses individuelles
    foreach (var entry in viewModel.Answers)
    {
        var result = new
        {
            IdQuestionnaireAnswer = savedMeta.ID,
            IdQuestion = entry.Key,
            Value = entry.Value
        };

        var resultResponse = await _httpClient.PostAsJsonAsync("api/QuestionnaireAnswerResults", result);
        resultResponse.EnsureSuccessStatusCode();
    }        }

        public Task<int> GetTotalPagesAsync()
        {
            return Task.FromResult(3);
        }

        public async Task<Questionnaires?> GetActiveQuestionnaireAsync()
        {
            var response = await _httpClient.GetAsync($"{_questionnaireApiUrl}active");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Questionnaires>();
            }

            return null;
        }
    }
}
