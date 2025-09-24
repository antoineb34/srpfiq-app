using System.Text.Json;
using System.Text;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;

namespace SRPFIQ_MVC.Services
{
    public class QuestionDisplayService: IQuestionDisplayService
    {
        private readonly IApiClientService _apiClient;
        private const string _baseUrl = "api/QuestionDisplay/";
        public QuestionDisplayService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }


        // Récupérer un questionnaire pour un user et une request
        public async Task<List<QuestionWithOptionsDTO>> GetQuestionnaireAsync(int questionnaireId, int requestId, int userId)
        {
            var url = $"{_baseUrl}questionnaire/{questionnaireId}/request/{requestId}/user/{userId}";
            return await _apiClient.GetAsync<List<QuestionWithOptionsDTO>>(url);
        }

        // Sauvegarder les réponses
        public async Task<bool> SaveAnswersAsync(QuestionnaireAnswersSubmissionDTO submission)
        {
            var url = $"{_baseUrl}answers";
            return await _apiClient.PostAsync<QuestionnaireAnswersSubmissionDTO, bool>(url, submission);
        }
    }

}
