using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionnaireAnswerService
    {
        Task<List<QuestionnaireAnswersViewModel>> GetAllAsync();
        Task<QuestionnaireAnswersViewModel> GetAllByIdRequestAsync(int idRequest);
        Task<QuestionnaireAnswersViewModel?> GetByIdAsync(int id);
        Task<QuestionnaireAnswersViewModel> CreateAsync(QuestionnaireAnswersViewModel resource);
        Task<QuestionnaireAnswersViewModel> UpdateAsync(int id, QuestionnaireAnswersViewModel resource);
        Task DeleteAsync(int id);
        Task DeleteAnswerResultAsync(int id);
        Task SavePageAsync(int questionnaireAnswerId, List<UserReponseDTO> answers);
        Task SubmitAsync(int questionnaireAnswerId);
        Task<int> GetOrCreateQuestionnaireAnswerAsync(int questionnaireId, int requestId, int userId);
        Task<QuestionnaireAnswersDTO?> GetByRequestAndQuestionnaireAsync(int id, int iD);
        Task<QuestionnaireDTOWithAnswers> GetWithResultsAsync(int questionnaireAnswerId);
        Task <CompositeAnswerDTO>UpdateCompositeAnswersAsync(int id, CompositeAnswerDTO compositeAnswers);
    }
}
