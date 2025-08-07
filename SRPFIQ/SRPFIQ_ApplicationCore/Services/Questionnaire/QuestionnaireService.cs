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
        private readonly IRepositoryCRUD<Questionnaires> _questionnairesRepository;
        private readonly IQuestionnaireAnswerService _answerService;

        public QuestionnaireService(IRepositoryCRUD<Questionnaires> questionnairesRepository, IQuestionnaireAnswerService answersRepository)
        {
            _questionnairesRepository = questionnairesRepository;
            _answerService = answersRepository;
        }

        public async Task<QuestionnaireDTO> CreateAsync(QuestionnaireDTO questionnaireAjout)
        {
            var entity = FromDto(questionnaireAjout);
            await _questionnairesRepository.AddAsync(entity);
            return ToDto(entity);
        }
        public Task<bool> ActivateAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var answer = await _answerService.GetAnswersByRequestIdAsync(id);
            if (answer != null) return false;

            var questionnaire = await _questionnairesRepository.GetByIdAsync(id);
            if (questionnaire == null) return false;

            await _questionnairesRepository.SaveChangesAsync();
            return true;
        }

        public async Task<QuestionnaireDTO> GetActiveQuestionnaireAsync()
        {
            var all = await _questionnairesRepository.GetAllAsync();
            var active = all.FirstOrDefault(q => q.Active);

            return active != null ? ToDto(active) : null;
        }

        public async Task<List<QuestionnaireDTO>> GetAllQuestionnaireDTOAsync()
        {
            var questionnaires = await _questionnairesRepository.GetAllAsync();
            if (questionnaires == null || !questionnaires.Any())
            {
                return new List<QuestionnaireDTO>();
            }

            return questionnaires.Select(ToDto).ToList();
        }

        public async Task<QuestionnaireDTO> GetByIdAsync(int id)
        {
            var entity = await _questionnairesRepository.GetByIdAsync(id);
            if (entity == null) return null;
            return ToDto(entity);
        }

        private static QuestionnaireDTO ToDto(Questionnaires entity)
        {
            return new QuestionnaireDTO
            {
                ID = entity.ID,
                Name = entity.Name,
                Description = entity.Description,
                Active = entity.Active,
                CreatedDate = entity.CreatedDate
            };
        }

        private static Questionnaires FromDto(QuestionnaireDTO dto)
        {
            return new Questionnaires
            {
                ID = dto.ID,
                Name = dto.Name,
                Description = dto.Description,
                Active = dto.Active,
                CreatedDate = dto.CreatedDate
            };
        }
    }
}
