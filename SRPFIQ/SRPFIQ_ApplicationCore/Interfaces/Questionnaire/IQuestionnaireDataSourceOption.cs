using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionnaireDataSourceOption
    {
        Task<bool> DesactiverOptionAsync(int optionId);
        Task<bool> ActiverOptionAsync(int optionId);
        Task<QuestionnaireDataSourceOptionsDto> AddOptionAsync(int dataSourceId, string displayName);
        Task<List<QuestionnaireDataSourceOptions>> GetDataSourceOptionsAsync();
    }
}
