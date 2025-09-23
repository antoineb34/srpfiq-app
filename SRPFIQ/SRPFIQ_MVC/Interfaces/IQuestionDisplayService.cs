using SRPFIQ_ApplicationCore.DTO.Questionnaire;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionDisplayService
    {
        Task<List<QuestionWithOptionsDTO>> GetQuestionnaireAsync(int questionnaireId, int requestId, int userId);
        Task<bool> SaveAnswersAsync(QuestionnaireAnswersSubmissionDTO submission);

    }
}
