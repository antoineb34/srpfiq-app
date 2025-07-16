using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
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
        private readonly IRepositoryCRUD<QuestionnaireAnswers> _answersRepository;

        public QuestionnaireAnswerService(IRepositoryCRUD<QuestionnaireAnswers> questionnaireAnswers)
        {
            _answersRepository = questionnaireAnswers;
        }
        public async Task<QuestionnaireAnswers> GetAnswersByRequestIdAsync(int requestId)
        {
            var allAnswers = await _answersRepository.GetAllAsync();
            return allAnswers.FirstOrDefault(a => a.IdRequest == requestId);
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

//bool hasAnswers = await _answersRepository
//    .AnyAsync(a => a.QuestionnaireId == id);
