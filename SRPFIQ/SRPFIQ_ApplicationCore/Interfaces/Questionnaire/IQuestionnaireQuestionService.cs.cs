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
        Task<List<QuestionnaireQuestionDTO>> GetByQuestionnaireIdAsync(int questionnaireId);
        Task<QuestionnaireQuestionDTO> GetByIdAsync(int id);
        Task<QuestionnaireQuestionDTO> CreateAsync(QuestionnaireQuestionDTO dto);
        Task<bool> UpdateAsync(QuestionnaireQuestionDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
