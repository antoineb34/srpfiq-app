using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionnaireDataSource
    {
        Task<List<QuestionnaireDataSourceDTO>> GetAllQuestionnaireDataSource();
        Task<bool> CanDeleteAsync(int id);
        Task DeleteAsync(int id);
        Task<QuestionnaireDataSourceDTO> CreateAsync(QuestionnaireDataSourceDTO questionnaireDataSourceAjout);
        Task<QuestionnaireDataSourceDTO> GetByIdAsync(int id);
        Task<bool> DesactiveAsync(int id);
        Task<bool> ActiveAsync(int id);
        Task<List<QuestionnaireDataSourceOptions>> GetOptionsByDataSourceIdAsync(int id);
        Task<List<QuestionnaireDataSourceOptions>> GetActiveOptionsByDataSourceIdAsync(int id);
        Task<QuestionnaireDataSourceDTO> SaveAsync(QuestionnaireDataSourceDTO dto);
    }
}
