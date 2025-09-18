using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IQuestionnaireAnswerService
    {
        Task<QuestionnaireAnswersDTO> GetByIdRequestAsync(int idRequest);
        Task<QuestionnaireAnswersDTO?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
