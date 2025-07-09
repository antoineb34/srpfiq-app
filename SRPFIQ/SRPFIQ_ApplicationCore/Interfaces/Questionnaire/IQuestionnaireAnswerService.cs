using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Interfaces.Questionnaire
{
    public interface IQuestionnaireAnswerService
    {
        Task<QuestionnaireAnswers> StartQuestionnaireAsync(int requestId, int questionnaireId);
        Task<bool> SaveAnswerAsync(int answerId, List<QuestionnaireAnswerResults> results);
        Task<bool> SubmitAsync(int answerId);
        Task<QuestionnaireAnswers> GetAnswersByRequestIdAsync(int requestId);
    }
}
