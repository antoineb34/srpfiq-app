using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IQuestionnaireAnswerService
    {
        Task<QuestionnaireAnswersDTO> GetByIdRequestAsync(int idRequest);
        Task<QuestionnaireAnswersDTO?> GetByIdAsync(int id);
        Task<CompositeAnswerDTO?> GetByIdResultAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<int> GetOrCreateQuestionnaireAnswerAsync(int questionnaireId, int requestId, int userId);
        Task SavePageAsync(int questionnaireAnswerId, List<UserReponseDTO> answers);
        Task SubmitAsync(int questionnaireAnswerId);
        Task<List<UserReponseDTO>> GetAnswersAsync(int questionnaireAnswerId);
        Task<QuestionnaireAnswersDTO?> GetByRequestAndQuestionnaireAsync(int requestId, int questionnaireId);
        Task<QuestionnaireDTOWithAnswers> GetWithResultsAsync(int questionnaireAnswerId);
        Task<QuestionnaireDTO> GetByIdWithQuestionsAsync(int id);
        Task<bool> DeleteAnswerResultAsync(int id);
        Task UpdateCompositeAnswersAsync(CompositeAnswerDTO compositeAnswers);
    }
}
