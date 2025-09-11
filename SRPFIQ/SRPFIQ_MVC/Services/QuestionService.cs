using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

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
    }
}
