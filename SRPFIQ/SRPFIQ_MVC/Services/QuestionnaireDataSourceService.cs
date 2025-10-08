using Elfie.Serialization;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Services
{
    public class QuestionnaireDataSourceService : IQuestionnaireDataSource
    {
        private readonly IApiClientService _apiClient;
        private const string _questionDataSourceApiUrl = "api/QuestionnaireDataSource/";

        public QuestionnaireDataSourceService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }
        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"{_questionDataSourceApiUrl}{id}");
        }

        public async Task<List<QuestionnaireDataSourceDTO>> GetAllQuestionnaireDataSource()
        {
            var dataSources = await _apiClient.GetAsync<List<QuestionnaireDataSourceDTO>>($"{_questionDataSourceApiUrl}");
            return dataSources;
        }

        public async Task<QuestionnaireDataSourceDTO> CreateAsync(QuestionnaireDataSourceDTO dto)
        {
            return await _apiClient.PostAsync<QuestionnaireDataSourceDTO, QuestionnaireDataSourceDTO>($"{_questionDataSourceApiUrl}", dto);
        }

        public async Task<QuestionnaireDataSourceDTO> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<QuestionnaireDataSourceDTO>($"{_questionDataSourceApiUrl}{id}");
        }
        public async Task<bool> ActiverAsync(int id)
        {
            var response = await _apiClient.PutAsync<object, bool>(
                $"{_questionDataSourceApiUrl}{id}/activer", null);

            return response;
        }
        public async Task<bool> DesactiverAsync(int id)
        {
            var response = await _apiClient.PutAsync<object, bool>(
                $"{_questionDataSourceApiUrl}{id}/desactiver", null);

            return response;
        }
        public async Task<List<QuestionnaireDataSourceOptions>> GetOptionsByDataSourceIdAsync(int id)
        {
            var response = await _apiClient.GetAsync<List<QuestionnaireDataSourceOptions>>($"{_questionDataSourceApiUrl}{id}/options");
            return response ?? new List<QuestionnaireDataSourceOptions>();
        }
        public async Task<List<QuestionnaireDataSourceOptions>> GetActiveOptionsByDataSourceIdAsync(int id)
        {
            var response = await _apiClient.GetAsync<List<QuestionnaireDataSourceOptions>>($"{_questionDataSourceApiUrl}{id}/optionsActive");
            return response ?? new List<QuestionnaireDataSourceOptions>();
        }
        public async Task<QuestionnaireDataSourceOptions> AddOptionAsync(int dataSourceId, string displayName)
        {
            var body = new QuestionnaireDataSourceOptions
            {
                IdQuestionnaireDataSource = dataSourceId,
                DisplayText = displayName,
                Active = true
            };
            var url = $"{_questionDataSourceApiUrl}{dataSourceId}/options";
            return await _apiClient.PostAsync<QuestionnaireDataSourceOptions, QuestionnaireDataSourceOptions>(url, body);
        }

        public async Task<bool> DesactiverOptionAsync(int optionId)
        {
            return await _apiClient.PutAsync<object, bool>(
                $"{_questionDataSourceApiUrl}options/{optionId}/desactiver", null);
        }
        public async Task<bool> ActiverOptionAsync(int optionId)
        {
            return await _apiClient.PutAsync<object, bool>(
                $"{_questionDataSourceApiUrl}options/{optionId}/activer", null);
        }

        public async Task<QuestionnaireDataSourceDTO> SaveAsync(QuestionnaireDataSourceDTO dto)
        {
            return await _apiClient.PostAsync<QuestionnaireDataSourceDTO, QuestionnaireDataSourceDTO>(
       $"{_questionDataSourceApiUrl}Save", dto);
        }

    }
}
