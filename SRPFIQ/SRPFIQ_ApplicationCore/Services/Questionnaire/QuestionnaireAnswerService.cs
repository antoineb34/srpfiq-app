using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Services.Questionnaire
{
    public class QuestionnaireAnswerService : IQuestionnaireAnswerService
    {
       
        public Task<QuestionnaireAnswers> GetAnswersByRequestIdAsync(int requestId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SaveAnswerAsync(int answerId, List<QuestionnaireAnswerResults> results)
        {
            throw new NotImplementedException();
        }

        public Task<QuestionnaireAnswers> StartQuestionnaireAsync(int requestId, int questionnaireId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SubmitAsync(int answerId)
        {
            throw new NotImplementedException();
        }
    }
}
