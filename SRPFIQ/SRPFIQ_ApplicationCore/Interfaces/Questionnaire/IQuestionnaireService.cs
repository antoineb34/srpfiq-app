using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionnaireService
    {
        Task<QuestionnaireDTO> GetActiveQuestionnaireAsync();
        Task<QuestionnaireDTO> GetActiveWithQuestionsAsync();
        Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync();
        Task<QuestionnaireDTO> GetByIdAsync(int id);
        Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO questionnaireAjout);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
