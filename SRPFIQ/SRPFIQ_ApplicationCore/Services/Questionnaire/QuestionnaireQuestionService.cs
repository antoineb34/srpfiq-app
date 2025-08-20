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
    public class QuestionnaireQuestionService : IQuestionnaireQuestionService
    {
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _repository;

        public QuestionnaireQuestionService(IRepositoryCRUD<QuestionnaireQuestions> repository)
        {
            _repository = repository;
        }

        public async Task<QuestionnaireQuestionDTO> CreateAsync(QuestionnaireQuestionDTO dto)
        {
            var entity = FromDto(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return ToDto(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;
            await _repository.DeleteAsync(entity);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<QuestionnaireQuestionDTO> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : ToDto(entity);
        }

        public async Task<List<QuestionnaireQuestionDTO>> GetByQuestionnaireIdAsync(int questionnaireId)
        {
            var all = await _repository.GetAllAsync();
            return all.Where(q => q.IdQuestionnaire == questionnaireId)
                      .OrderBy(q => q.Order)
                      .Select(ToDto)
                      .ToList();
        }

        public async Task<bool> UpdateAsync(QuestionnaireQuestionDTO dto)
        {
            var entity = await _repository.GetByIdAsync(dto.ID);
            if (entity == null) return false;

            entity.IdQuestionnaire = dto.IdQuestionnaire;
            entity.Order = dto.Order;
            entity.Active = dto.Active;
            entity.Name = dto.Name;
            entity.Title = dto.Title;
            entity.ShortTitle = dto.ShortTitle;
            entity.Instructions = dto.Instructions;
            entity.IdMainDataType = dto.IdMainDataType;
            entity.IdMainDataSource = dto.IdMainDataSource;
            entity.IdSubDataType = dto.IdSubDataType;
            entity.IdSubDataSource = dto.IdSubDataSource;

            await _repository.SaveChangesAsync();
            return true;
        }

        private static QuestionnaireQuestionDTO ToDto(QuestionnaireQuestions q) => new QuestionnaireQuestionDTO
        {
            ID = q.ID,
            IdQuestionnaire = q.IdQuestionnaire,
            Order = q.Order,
            Active = q.Active,
            Name = q.Name,
            Title = q.Title,
            ShortTitle = q.ShortTitle,
            Instructions = q.Instructions,
            IdMainDataType = q.IdMainDataType,
            IdMainDataSource = q.IdMainDataSource,
            IdSubDataType = q.IdSubDataType,
            IdSubDataSource = q.IdSubDataSource,
            Options = q.QuestionnairesDataSources?.Options
            .Where(o => o.Active)
            .Select(o => new QuestionnaireDataSourceOptionDTO
            {
                ID = o.ID,
                DisplayText = o.DisplayText,
                Active = o.Active
            }).ToList() ?? new List<QuestionnaireDataSourceOptionDTO>()
        };

        private static QuestionnaireQuestions FromDto(QuestionnaireQuestionDTO dto) => new QuestionnaireQuestions
        {
            ID = dto.ID,
            IdQuestionnaire = dto.IdQuestionnaire,
            Order = dto.Order,
            Active = dto.Active,
            Name = dto.Name,
            Title = dto.Title,
            ShortTitle = dto.ShortTitle,
            Instructions = dto.Instructions,
            IdMainDataType = dto.IdMainDataType,
            IdMainDataSource = dto.IdMainDataSource,
            IdSubDataType = dto.IdSubDataType,
            IdSubDataSource = dto.IdSubDataSource
        };
    }
}
