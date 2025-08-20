using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionnaireService
    {
        Task<List<Questionnaires>> GetAllAsync();
        Task<Questionnaires?> GetByIdAsync(int id);
        Task<Questionnaires> CreateAsync(Questionnaires resource);
        Task<Questionnaires> UpdateAsync(int id, Questionnaires resource);
        Task DeleteAsync(int id);
        Task<QuestionnaireModelView> GetQuestionnairePageAsync(int requestId, int page);
        Task SaveAnswersAsync(QuestionnaireModelView viewModel);
        Task<int> GetTotalPagesAsync(); // Ex. 3 pages comme dans l'image
        Task<Questionnaires?> GetActiveQuestionnaireAsync();
    }
}
