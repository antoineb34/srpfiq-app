using SRPFIQ_MVC.DTOs.Questionnaire;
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

        public async Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO resource)
        {
           return await _apiClient.PostAsync< QuestionnaireDTO, QuestionnaireDTO>($"{_questionnaireApiUrl}", resource);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _apiClient.DeleteAsync($"{_questionnaireApiUrl}{id}");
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
            return await _apiClient.GetAsync<Questionnaires>($"{_questionnaireApiUrl.TrimEnd('/')}/{id}");
        }
        public async Task<QuestionnaireDTO> GetByIdAsyncDTO(int id)
        {
            return await _apiClient.GetAsync<QuestionnaireDTO>($"{_questionnaireApiUrl.TrimEnd('/')}/{id}");
        }

        public async Task<Questionnaires> UpdateAsync(int id, Questionnaires resource)
        {
            return await _apiClient.PutAsync<Questionnaires, Questionnaires>($"{_questionnaireApiUrl}/{id}", resource);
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

        public async Task<QuestionnaireDTO> GetActiveWithQuestionsAsync()
        {
            return await _apiClient.GetAsync<QuestionnaireDTO>($"{_questionnaireApiUrl}questionnaireActive");
        }
    }
}
