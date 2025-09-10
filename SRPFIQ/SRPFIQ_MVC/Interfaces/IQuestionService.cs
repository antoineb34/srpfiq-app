namespace SRPFIQ_MVC.Interfaces
{
    public interface IQuestionService
    {
        Task<List<SRPFIQ_ApplicationCore.DTO.Questionnaire.QuestionsDTO>> GetQuestionsByQuestionnaireIdAsync(int idQuestionnaire);
        Task<bool> MoveDownAsync(int id);
        Task<bool> MoveUpAsync(int id);
    }
}
