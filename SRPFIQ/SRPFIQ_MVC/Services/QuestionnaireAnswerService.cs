using Microsoft.AspNetCore.Http.HttpResults;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Services
{
    public class QuestionnaireAnswerService : IQuestionnaireAnswerService
    {
        private readonly IApiClientService _apiClient;

        public QuestionnaireAnswerService(IApiClientService apiClient) 
        { 
            _apiClient = apiClient;
        }
        public async Task<QuestionnaireAnswersViewModel> CreateAsync(QuestionnaireAnswersViewModel questionnaire)
        {
            return await _apiClient.PostAsync<QuestionnaireAnswersViewModel, QuestionnaireAnswersViewModel>("api/QuestionnaireAnswers", questionnaire);

        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/QuestionnaireAnswers/{id}");
        }

        public async Task<List<QuestionnaireAnswersViewModel>> GetAllAsync()
        {
            var result = await _apiClient.GetAsync< List<QuestionnaireAnswersViewModel>>($"api/QuestionnaireAnswers");
            return result;
        }
        public async Task<QuestionnaireAnswersViewModel> GetAllByIdRequestAsync(int idRequest)
        {
            var result = await _apiClient.GetAsync<QuestionnaireAnswersViewModel>($"api/QuestionnaireAnswers/byRequest/{idRequest}");
            return result;
        }
        public async Task<QuestionnaireAnswersViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<QuestionnaireAnswersViewModel>($"api/QuestionnaireAnswers/{id}");
        }

        public async Task<QuestionnaireAnswersViewModel> UpdateAsync(int id, QuestionnaireAnswersViewModel questionnaire)
        {
            return await _apiClient.PutAsync<QuestionnaireAnswersViewModel, QuestionnaireAnswersViewModel>($"api/QuestionnaireAnswers/{id}", questionnaire);
        }
    }
}
