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
            var result = new List<QuestionWithOptionsDTO>();

            try
            {
                // 1. Récupérer toutes les questions
                var questions = await _questionsRepository.GetByConditionAsync(q => q.IdQuestionnaire == questionnaireId);
                var questionsList = questions.ToList(); // Matérialiser la liste

                if (!questionsList.Any())
                    return result;

                // 2. Récupérer toutes les réponses existantes
                var existingAnswers = await _answersRepository.GetByConditionAsync(
                    qa => qa.IdQuestionnaire == questionnaireId &&
                          qa.IdRequest == requestId &&
                          qa.IdUser == userId);
                var answersList = existingAnswers.ToList(); // Matérialiser la liste

                // 3. Récupérer tous les DataSource IDs uniques
                var dataSourceIds = questionsList
                    .Where(q => q.IdMainDataSource.HasValue)
                    .Select(q => q.IdMainDataSource.Value)
                    .Distinct()
                    .ToList();

                // 4. Récupérer toutes les options nécessaires
                Dictionary<int, List<QuestionnaireDataSourceOptions>> optionsByDataSource = new Dictionary<int, List<QuestionnaireDataSourceOptions>>();

                if (dataSourceIds.Any())
                {
                    foreach (var dataSourceId in dataSourceIds)
                    {
                        var options = await _dataSourceOptionsRepository.GetByConditionAsync(
                            dso => dso.IdQuestionnaireDataSource == dataSourceId);
                        optionsByDataSource[dataSourceId] = options.ToList();
                    }
                }

                // 5. Construire le résultat
                foreach (var question in questionsList)
                {
                    var questionDto = new QuestionWithOptionsDTO
                    {
                        IdQuestion = question.ID,
                        Titre = question.Title,
                        Instructions = question.Instructions,
                        IdMainDataSource = question.IdMainDataSource,
                        Options = new List<OptionDTO>()
                    };

                    // Ajouter les options
                    if (question.IdMainDataSource.HasValue &&
                        optionsByDataSource.ContainsKey(question.IdMainDataSource.Value))
                    {
                        questionDto.Options = optionsByDataSource[question.IdMainDataSource.Value]
                            .Select(option => new OptionDTO
                            {
                                Id = option.ID,
                                DisplayText = option.DisplayText,
                                Value = option.DisplayText
                            }).ToList();
                    }

                    // Ajouter la réponse existante
                    var existingAnswer = answersList.FirstOrDefault(ea => ea.IdQuestionnaire == question.ID);
                    //questionDto.ExistingAnswer = existingAnswer?.Answer;

                    result.Add(questionDto);
                }

                return result;
            }
            catch (Exception ex)
            {
                // Log l'exception complète
                throw new Exception($"Erreur dans GetQuestionnaireForUserRequestAsync: {ex.Message}", ex);
            }
        }
    }
}