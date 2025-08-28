using SRPFIQ_ApplicationCore.DTO.CreateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.UpdateQuestionnaireAnswers;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IQuestionnaireAnswerService
    {
        Task<QuestionnaireAnswersDTO> GetByIdRequestAsync(int idRequest);
        Task<QuestionnaireAnswersDTO?> GetByIdAsync(int id);
        Task<QuestionnaireAnswersDTO> CreateAsync(CreateQuestionnaireAnswersDTO QuestionnaireAnswers);
        Task<bool> UpdateAsync(int id, UpdateQuestionnaireAnswersDTO QuestionnaireAnswers);
        Task<bool> DeleteAsync(int id);
    }
}
