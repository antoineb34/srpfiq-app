using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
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
    public class QuestionnaireService : IQuestionnaireService
    {
        private readonly IRepositoryCRUD<Questionnaires> _repositoryCRUD;
        private readonly IRepositoryCRUD<QuestionnaireAnswers> _repositoryAnswers;
        private readonly IMapper _mapper;
        private readonly IQuestionnaireAnswerService _answerService;

        public QuestionnaireService(IRepositoryCRUD<Questionnaires> questionnairesRepository, IRepositoryCRUD<QuestionnaireAnswers> questionnairesAnswerRepository, IMapper mapper, IQuestionnaireAnswerService answersRepository)
        {
            _repositoryCRUD = questionnairesRepository;
            _repositoryAnswers = questionnairesAnswerRepository;
            _mapper = mapper;
            _answerService = answersRepository;
        }

        public async Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO questionnaireAjout)
        {
            var entity = _mapper.Map<Questionnaires>(questionnaireAjout);
            await _repositoryCRUD.AddAsync(entity);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<QuestionnaireDTO>(entity);
        }
        public Task<bool> ActivateAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var answer = await _answerService.GetByIdRequestAsync(id);
            if (answer != null) return false;

            var questionnaire = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaire == null) return false;

            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<QuestionnaireDTO> GetActiveQuestionnaireAsync()
        {
            var questionnaire = await _repositoryCRUD.GetByConditionAsync(q => q.Active);
            var active = questionnaire.FirstOrDefault();

            return active != null ? _mapper.Map<QuestionnaireDTO>(active) : null;
        }


        public async Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync()
        {
            var questionnaires = await _repositoryCRUD.GetAllAsync();
            if (questionnaires == null || !questionnaires.Any())
            {
                return new List<QuestionnaireDTO>();
            }

            return questionnaires.Select(_mapper.Map<QuestionnaireDTO>).ToList();
        }

        public async Task<QuestionnaireDTO> GetByIdAsync(int id)
        {
            var entity = await _repositoryCRUD.GetByIdAsync(id);
            return _mapper.Map<QuestionnaireDTO>(entity);
        }
    }
}
