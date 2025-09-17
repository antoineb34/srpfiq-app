using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.CreateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.UpdateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services.Questionnaire
{
    public class QuestionnaireAnswerService : IQuestionnaireAnswerService
    {
        private readonly IRepositoryCRUD<QuestionnaireAnswers> _repositoryCRUD;
        private readonly IMapper _mapper;

        public QuestionnaireAnswerService(IRepositoryCRUD<QuestionnaireAnswers> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }
        public async Task<QuestionnaireAnswersDTO> CreateAsync(CreateQuestionnaireAnswersDTO dto)
        {
            var questionnaireAnswer = _mapper.Map<QuestionnaireAnswers>(dto);
            await _repositoryCRUD.AddAsync(questionnaireAnswer);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<QuestionnaireAnswersDTO>(questionnaireAnswer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return false;

            await _repositoryCRUD.DeleteAsync(questionnaireAnswer);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<QuestionnaireAnswersDTO> GetByIdRequestAsync(int idRequest)
        {
            var filteredQuestionnaireAnswers = await _repositoryCRUD.GetByConditionAsync(m => m.IdRequest == idRequest);
            var firstFilteredQuestionnaireAnswers = filteredQuestionnaireAnswers.FirstOrDefault(); ;
            return _mapper.Map<QuestionnaireAnswersDTO>(firstFilteredQuestionnaireAnswers);
        }

        public async Task<QuestionnaireAnswersDTO?> GetByIdAsync(int id)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return null;

            return _mapper.Map<QuestionnaireAnswersDTO>(questionnaireAnswer);
        }

        public async Task<bool> UpdateAsync(int id, UpdateQuestionnaireAnswersDTO dto)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return false;

            _mapper.Map(dto, questionnaireAnswer);
            await _repositoryCRUD.UpdateAsync(questionnaireAnswer);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}