using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionnaireService
    {
        Task<List<Questionnaires>> GetAllAsync();
        Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync();
        Task<Questionnaires?> GetByIdAsync(int id);
        Task<QuestionnaireDTO> GetByIdAsyncDTO(int id);
        Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO resource);
        Task<Questionnaires> UpdateAsync(int id, Questionnaires resource);
        Task<bool> DeleteAsync(int id);
        Task<Questionnaires?> GetActiveQuestionnaireAsync();
        Task<bool> ActivateAsync(int id);
        Task<QuestionnaireDTO> GetActiveWithQuestionsAsync();

    }
}
