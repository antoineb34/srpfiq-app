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
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _questions;
        private readonly IMapper _mapper;
        private readonly IQuestionnaireAnswerService _answerService;

        public QuestionnaireService(IRepositoryCRUD<Questionnaires> questionnairesRepository, IRepositoryCRUD<QuestionnaireAnswers> questionnairesAnswerRepository, IMapper mapper, IQuestionnaireAnswerService answersRepository, IRepositoryCRUD<QuestionnaireQuestions> questions)
        {
            _repositoryCRUD = questionnairesRepository;
            _repositoryAnswers = questionnairesAnswerRepository;
            _mapper = mapper;
            _answerService = answersRepository;
            _questions = questions;
        }

        public async Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO questionnaireAjout)
        {
            var entity = _mapper.Map<Questionnaires>(questionnaireAjout);
            await _repositoryCRUD.AddAsync(entity);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<QuestionnaireDTO>(entity);
        }
        public async Task<bool> ActivateAsync(int id)
        {
            // Récupérer le questionnaire à activer
            var questionnaireToActivate = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireToActivate == null)
                return false; 

            // Désactiver l'ancien questionnaire actif (s'il y en a un)
            var allQuestionnaires = await _repositoryCRUD.GetAllAsync();
            var actif = allQuestionnaires.FirstOrDefault(q => q.Active && q.ID != id);
            if (actif != null)
            {
                actif.Active = false;
                await _repositoryCRUD.UpdateAsync(actif);
            }

            // Activer le questionnaire sélectionné
            questionnaireToActivate.Active = true;
            await _repositoryCRUD.UpdateAsync(questionnaireToActivate);

            // Sauvegarder les changements
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var questionnaire = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaire == null)
                return false;

            // Vérifier s'il existe des questions associées à ce questionnaire
            var toutesLesQuestions = await _questions.GetAllAsync();
            var questionsAssociees = toutesLesQuestions.Where(q => q.IdQuestionnaire == id);
            if (questionsAssociees.Any())
                return false;

            // Supprime le questionnaire
            await _repositoryCRUD.DeleteAsync(questionnaire);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<QuestionnaireDTO> GetActiveQuestionnaireAsync()
        {
            var questionnaire = _repositoryCRUD.GetByCondition(q => q.Active);
            var active = questionnaire.FirstOrDefault();

            return active != null ? _mapper.Map<QuestionnaireDTO>(active) : null;
        }
        public async Task<QuestionnaireDTO> GetActiveWithQuestionsAsync()
        {
            var questionnaire =  _repositoryCRUD.GetByCondition(q => q.Active);
            var active = questionnaire.FirstOrDefault();
            if (active == null) return null;
            var questions =  _questions.GetByCondition(q => q.IdQuestionnaire == active.ID && q.Active);
            var dto = _mapper.Map<QuestionnaireDTO>(active);
            dto.Questions = _mapper.Map<List<QuestionsDTO>>(questions);

            return dto;
        }

        public async Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync()
        {
            var questionnaires = await _repositoryCRUD.GetAllAsync();
            if (questionnaires == null || !questionnaires.Any())
            {
                return new List<QuestionnaireDTO>();
            }
            var result = new List<QuestionnaireDTO>();

            foreach (var q in questionnaires)
            {
                var dto = _mapper.Map<QuestionnaireDTO>(q);
                var hasAnswers = await _repositoryAnswers.ExistsAsync(a => a.IdQuestionnaire == q.ID);
                dto.PeutEtreSupprime = !hasAnswers;

                result.Add(dto);
            }

            return result;
        }

        public async Task<QuestionnaireDTO> GetByIdAsync(int id)
        {
            var entity = await _repositoryCRUD.GetByIdAsync(id);
            return _mapper.Map<QuestionnaireDTO>(entity);
        }
    }
}
