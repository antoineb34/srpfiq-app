using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionnaireQuestionService
    {
        Task<List<QuestionsDTO>> GetQuestionsByQuestionnaireIdAsync(int questionnaireId);
        Task<QuestionsDTO> GetByIdAsync(int id);
        Task<QuestionsDTO> CreateAsync(QuestionsDTO questionAjout);
        Task<bool> UpdateAsync(QuestionsDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> MoveUpAsync(int id);
        Task<bool> MoveDownAsync(int id);
        Task<IEnumerable<QuestionnaireDataSourceDTO>> GetActiveDataSourcesAsync();
        Task<bool> DesactiverQuestionAsync(int optionId);
        Task<bool> ActiverQuestionAsync(int optionId);
    }
}
