using Humanizer;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;
using System.Net.Http;

namespace SRPFIQ_MVC.Services
{
    public class QuestionService:IQuestionService
    {
        private readonly IApiClientService _apiClient;
        private const string _questionApiUrl = "api/QuestionnaireQuestions/";

        public QuestionService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<QuestionsDTO>> GetQuestionsByQuestionnaireIdAsync(int idQuestionnaire)
        {
            var response = await _apiClient.GetAsync<List<QuestionsDTO>>($"{_questionApiUrl}questionnaire/{idQuestionnaire}");
            return response;
        }
        public async Task<bool> MoveUpAsync(int id)
        {
            var response = await _apiClient.PostAsync<object, bool>($"{_questionApiUrl}{id}/monter", null);
            return response;
        }

        public async Task<bool> MoveDownAsync(int id)
        {
            var response = await _apiClient.PostAsync<object, bool>($"{_questionApiUrl}{id}/descendre", null);
            return response;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _apiClient.DeleteAsync($"{_questionApiUrl}{id}");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<QuestionsDTO> CreateAsync(QuestionsDTO resource)
        {
            return await _apiClient.PostAsync<QuestionsDTO, QuestionsDTO>($"{_questionApiUrl}", resource);
        }
        public async Task<QuestionsDTO> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<QuestionsDTO>($"{_questionApiUrl}/{id}");
        }

        public async Task<bool> UpdateAsync(QuestionManageVM vm)
        {
            var response = await _apiClient.PutAsync<QuestionManageVM, bool>($"api/Questions/{vm.ID}", vm);

            return response;
        }
        public async Task<IEnumerable<QuestionnaireDataSourceDTO>> GetActiveDataSourcesAsync()
        {
            return await _apiClient.GetAsync<IEnumerable<QuestionnaireDataSourceDTO>>($"{_questionApiUrl}/GetActiveDataSources");
        }

        public async Task<bool> DesactiverAsync(int id)
        {
            var response = await _apiClient.PutAsync<object, bool>(
                $"{_questionApiUrl}{id}/desactiver", null);

            return response;
        }

        public async Task<bool> ActiverAsync(int id)
        {
            var response = await _apiClient.PutAsync<object, bool>(
                $"{_questionApiUrl}{id}/activer", null);

            return response;
        }
    }
}
