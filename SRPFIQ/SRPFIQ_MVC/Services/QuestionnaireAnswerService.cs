using Microsoft.AspNetCore.Http.HttpResults;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;
using System.Net.Http;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_MVC.Services
{
    [Authorize]
    public class QuestionnaireAnswerService : IQuestionnaireAnswerService
    {
        private readonly IApiClientService _apiClient;
        private const string _answersApiUrl = "api/QuestionnaireAnswer/";

        public QuestionnaireAnswerService(IApiClientService apiClient) 
        { 
            _apiClient = apiClient;
        }
        public async Task<QuestionnaireAnswersViewModel> CreateAsync(QuestionnaireAnswersViewModel questionnaire)
        {
            return await _apiClient.PostAsync<QuestionnaireAnswersViewModel, QuestionnaireAnswersViewModel>($"{_answersApiUrl}", questionnaire);

        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"{_answersApiUrl}{id}");
        }
        public async Task DeleteAnswerResultAsync(int id)
        {
            await _apiClient.DeleteAsync($"{_answersApiUrl}Result/{id}");
        }

        public async Task<List<QuestionnaireAnswersViewModel>> GetAllAsync()
        {
            var result = await _apiClient.GetAsync< List<QuestionnaireAnswersViewModel>>($"{_answersApiUrl}");
            return result;
        }
        public async Task<QuestionnaireAnswersViewModel> GetAllByIdRequestAsync(int idRequest)
        {
            var result = await _apiClient.GetAsync<QuestionnaireAnswersViewModel>($"{_answersApiUrl}byRequest/{idRequest}");
            return result;
        }
        public async Task<QuestionnaireAnswersViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<QuestionnaireAnswersViewModel>($"{_answersApiUrl}{id}");
        }

        public async Task<QuestionnaireAnswersViewModel> UpdateAsync(int id, QuestionnaireAnswersViewModel questionnaire)
        {
            return await _apiClient.PutAsync<QuestionnaireAnswersViewModel, QuestionnaireAnswersViewModel>($"{_answersApiUrl}{id}", questionnaire);
        }

        public async Task SavePageAsync(int questionnaireAnswerId, List<UserReponseDTO> answers)
        {
            // Envoyer directement la liste comme l’API l’attend
            await _apiClient.PostAsync<List<UserReponseDTO>, object>(
                $"{_answersApiUrl}save-page/{questionnaireAnswerId}",
                answers
            );
        }

        public async Task SubmitAsync(int questionnaireAnswerId)
        {
            await _apiClient.PostAsync<object, object>(
                $"{_answersApiUrl}submit/{questionnaireAnswerId}",
                new { }
            );
        }

        public async Task<int> GetOrCreateQuestionnaireAnswerAsync(int questionnaireId, int requestId, int userId)
        {
            var enregistrement = new
            {
                IdQuestionnaire = questionnaireId, 
                IdRequest = requestId,
                IdUser = userId
            };

            var result = await _apiClient.PostAsync<object, getOrCreate>(
                $"{_answersApiUrl}getOrCreate",
                enregistrement
            );

            return result?.QuestionnaireAnswerId ?? 0;
        }

        public async Task<QuestionnaireAnswersDTO?> GetByRequestAndQuestionnaireAsync(int requestId, int questionnaireId)
        {
            var url = $"{_answersApiUrl}by-request/{requestId}/questionnaire/{questionnaireId}";
            return await _apiClient.GetAsync<QuestionnaireAnswersDTO>(url);
        }

        public async Task<QuestionnaireDTOWithAnswers> GetWithResultsAsync(int questionnaireAnswerId)
        {
            var url = $"{_answersApiUrl}get-with-results/{questionnaireAnswerId}";

            return await _apiClient.GetAsync<QuestionnaireDTOWithAnswers>(url);
        }

        public async Task<CompositeAnswerDTO> UpdateCompositeAnswersAsync(int id, CompositeAnswerDTO compositeAnswers)
        {
            return await _apiClient.PutAsync<CompositeAnswerDTO, CompositeAnswerDTO>($"{_answersApiUrl}Result/{id}", compositeAnswers);
        }
    }
}
