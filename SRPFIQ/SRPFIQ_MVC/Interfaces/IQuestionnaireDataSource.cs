using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionnaireDataSource
    {
        Task<List<QuestionnaireDataSourceDTO>> GetAllQuestionnaireDataSource();
        Task DeleteAsync(int id);
        Task<QuestionnaireDataSourceDTO> CreateAsync(QuestionnaireDataSourceDTO dto);
        Task<QuestionnaireDataSourceDTO> GetByIdAsync(int id);
        Task<bool> DesactiverAsync(int id);
        Task<bool> ActiverAsync(int id);
        Task<List<QuestionnaireDataSourceOptions>> GetOptionsByDataSourceIdAsync(int id);
        Task<List<QuestionnaireDataSourceOptions>> GetActiveOptionsByDataSourceIdAsync(int id);
        Task<QuestionnaireDataSourceOptions> AddOptionAsync(int dataSourceId, string displayName);
        Task<bool> DesactiverOptionAsync(int optionId);
        Task<bool> ActiverOptionAsync(int optionId);
        Task<QuestionnaireDataSourceDTO> SaveAsync(QuestionnaireDataSourceDTO dto);
    }
}
