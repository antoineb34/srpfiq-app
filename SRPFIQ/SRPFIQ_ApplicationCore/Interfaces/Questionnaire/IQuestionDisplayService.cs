using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionDisplayService
    {
        Task<List<QuestionWithOptionsDTO>> GetQuestionnaireForUserRequestAsync(int questionnaireId, int requestId, int userId);
        Task<bool> SaveAnswersAsync(QuestionnaireAnswersSubmissionDTO submission);
    }
}
