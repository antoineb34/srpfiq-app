using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Services.Questionnaire
{
    public class QuestionDisplayService : IQuestionDisplayService
    {
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _questionsRepository;
        private readonly IRepositoryCRUD<QuestionnaireDataSources> _dataSourceRepository;
        private readonly IRepositoryCRUD<QuestionnaireDataSourceOptions> _dataSourceOptionsRepository;
        private readonly IRepositoryCRUD<QuestionnaireAnswers> _answersRepository;
        private readonly IMapper _mapper;

        public QuestionDisplayService(
            IRepositoryCRUD<QuestionnaireQuestions> questionsRepository,
            IRepositoryCRUD<QuestionnaireDataSources> dataSourceRepository,
            IRepositoryCRUD<QuestionnaireDataSourceOptions> dataSourceOptionsRepository,
            IRepositoryCRUD<QuestionnaireAnswers> answersRepository,
            IMapper mapper)
        {
            _questionsRepository = questionsRepository;
            _dataSourceRepository = dataSourceRepository;
            _dataSourceOptionsRepository = dataSourceOptionsRepository;
            _answersRepository = answersRepository;
            _mapper = mapper;
        }

        public async Task<List<QuestionWithOptionsDTO>> GetQuestionnaireForUserRequestAsync(int questionnaireId, int requestId, int userId)
        {
            // Récupérer toutes les questions du questionnaire
            var questions = await _questionsRepository.GetByConditionAsync(q => q.IdQuestionnaire == questionnaireId);

            var result = new List<QuestionWithOptionsDTO>();

            foreach (var question in questions)
            {
                var questionDto = new QuestionWithOptionsDTO
                {
                    IdQuestion = question.ID,
                    Titre = question.Title,
                    Instructions = question.Instructions,
                    IdMainDataSource = question.IdMainDataSource,
                    Options = new List<OptionDTO>()
                };

                // Récupérer les options si IdMainDataSource existe
                if (question.IdMainDataSource.HasValue)
                {
                    var options = await _dataSourceOptionsRepository.GetByConditionAsync(
                        dso => dso.IdQuestionnaireDataSource == question.IdMainDataSource.Value);

                    questionDto.Options = options.Select(option => new OptionDTO
                    {
                        Id = option.ID,
                        DisplayText = option.DisplayText,
                        Value = option.DisplayText 
                    }).ToList();
                }

                // Récupérer la réponse existante si elle existe
                var existingAnswers = await _answersRepository.GetByConditionAsync(
                    qa => qa.IdQuestionnaire == questionnaireId &&
                          qa.IdRequest == requestId &&
                          qa.IdUser == userId);

                var existingAnswer = existingAnswers.FirstOrDefault();
                //questionDto.ExistingAnswer = existingAnswer?.IdStatus;

                result.Add(questionDto);
            }

            return result;
        }

        public async Task<bool> SaveAnswersAsync(QuestionnaireAnswersSubmissionDTO submission)
        {
            try
            {
                foreach (var answer in submission.Answers)
                {
                    // Vérifier si une réponse existe déjà
                    var existingAnswers = await _answersRepository.GetByConditionAsync(
                        qa => qa.IdQuestionnaire == submission.QuestionnaireId &&
                              qa.IdRequest == submission.RequestId &&
                              qa.IdUser == submission.UserId);

                    var existingAnswer = existingAnswers.FirstOrDefault();

                    if (existingAnswer != null)
                    {
                        // Mettre à jour la réponse existante
                        //existingAnswer.Answer = answer.AnswerValue;
                        existingAnswer.LastModifiedDate = DateTime.Now;
                        await _answersRepository.UpdateAsync(existingAnswer);
                    }
                    else
                    {
                        // Créer une nouvelle réponse
                        var newAnswer = new QuestionnaireAnswers
                        {
                            IdQuestionnaire = submission.QuestionnaireId,
                            IdRequest = submission.RequestId,
                            IdUser = submission.UserId,
                            //Answer = answer.AnswerValue,
                            LastModifiedDate = DateTime.Now
                        };
                        await _answersRepository.AddAsync(newAnswer);
                    }
                }

                await _answersRepository.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}