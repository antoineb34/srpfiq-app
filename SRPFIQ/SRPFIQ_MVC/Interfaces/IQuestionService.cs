using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionService
    {
        Task<List<SRPFIQ_ApplicationCore.DTO.Questionnaire.QuestionsDTO>> GetQuestionsByQuestionnaireIdAsync(int idQuestionnaire);
        Task<QuestionsDTO> CreateAsync(QuestionsDTO resource);

        Task<bool> MoveDownAsync(int id);
        Task<bool> MoveUpAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
