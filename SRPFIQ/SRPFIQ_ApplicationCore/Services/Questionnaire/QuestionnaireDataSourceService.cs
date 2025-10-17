using AutoMapper;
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
    public class QuestionnaireDataSourceService: IQuestionnaireDataSource
    {
        private readonly IRepositoryCRUD<QuestionnaireDataSources> _repositoryDataSource;
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _repositoryQuestion;
        private readonly IRepositoryCRUD<QuestionnaireDataSourceOptions> _optionsRepository;

        private readonly IMapper _mapper;

        public QuestionnaireDataSourceService(IRepositoryCRUD<QuestionnaireDataSources> repositoryDataSource, IRepositoryCRUD<QuestionnaireQuestions> repositoryQuestion, IMapper mapper, IRepositoryCRUD<QuestionnaireDataSourceOptions> optionsRepository)
        {
            _repositoryDataSource = repositoryDataSource;
            _repositoryQuestion = repositoryQuestion;
            _mapper = mapper;
            _optionsRepository = optionsRepository;
        }

        public async Task<bool> ActiveAsync(int id)
        {
            var questionnaire = await _repositoryDataSource.GetByIdAsync(id);
            if (questionnaire == null)
                return false;

            // Activer le questionnaire data source sélectionné
            questionnaire.Active = true;
            await _repositoryDataSource.UpdateAsync(questionnaire);

            // Sauvegarder les changements
            await _repositoryDataSource.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CanDeleteAsync(int id)
        {
            var used = await _repositoryQuestion.ExistsAsync(q => q.IdMainDataSource == id || q.IdSubDataSource == id);
            return !used;
        }

        public async Task<QuestionnaireDataSourceDTO> CreateAsync(QuestionnaireDataSourceDTO questionnaireDataSourceAjout)
        {
            questionnaireDataSourceAjout.Active = true;
            var entity = _mapper.Map<QuestionnaireDataSources>(questionnaireDataSourceAjout);
            await _repositoryDataSource.AddAsync(entity);
            await _repositoryDataSource.SaveChangesAsync();

            return _mapper.Map<QuestionnaireDataSourceDTO>(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repositoryDataSource.GetByIdAsync(id);

            if (entity != null)
            {
                _repositoryDataSource.DeleteAsync(entity);
                await _repositoryDataSource.SaveChangesAsync();
            }
        }

        public async Task<bool> DesactiveAsync(int id)
        {
            var questionnaire = await _repositoryDataSource.GetByIdAsync(id);
            if (questionnaire == null)
                return false;

            // Désactiver le questionnaire data source sélectionné
            questionnaire.Active = false;
            await _repositoryDataSource.UpdateAsync(questionnaire);

            // Sauvegarder les changements
            await _repositoryDataSource.SaveChangesAsync();

            return true;
        }
        public async Task<List<QuestionnaireDataSourceDTO>> GetAllQuestionnaireDataSource()
        {
            var dataSources = await _repositoryDataSource.GetAllAsync();
            if (dataSources == null || !dataSources.Any())
            {
                return new List<QuestionnaireDataSourceDTO>();
            }
            var result = new List<QuestionnaireDataSourceDTO>();

            foreach (var q in dataSources)
            {
                var dto = _mapper.Map<QuestionnaireDataSourceDTO>(q);
                var hasAnswers = await _repositoryQuestion.ExistsAsync(a => a.IdMainDataSource == q.ID);
                dto.PeutEtreSupprime = !hasAnswers;

                result.Add(dto);
            }

            return result;
        }

        public async Task<QuestionnaireDataSourceDTO> GetByIdAsync(int id)
        {
            var entity = await _repositoryDataSource.GetByIdAsync(id);
            return _mapper.Map<QuestionnaireDataSourceDTO>(entity);
        }

        public async Task<List<QuestionnaireDataSourceOptions>> GetOptionsByDataSourceIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID de la source doit être supérieur à 0.", nameof(id));

            var options = await _optionsRepository.ListAsync();

            // Filtrer en mémoire
            return options.Where(o => o.IdQuestionnaireDataSource == id).ToList();
        }

        public async Task<List<QuestionnaireDataSourceOptions>> GetActiveOptionsByDataSourceIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID de la source doit être supérieur à 0.", nameof(id));

            var options = await _optionsRepository.ListAsync();

            // Filtrer en mémoire pour les options actives uniquement
            return options.Where(o => o.IdQuestionnaireDataSource == id && o.Active).ToList();
        }

        public async Task<QuestionnaireDataSourceDTO> SaveAsync(QuestionnaireDataSourceDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Vérifie si l'entité existe déjà
            var existingEntity = await _repositoryDataSource.GetByIdAsync(dto.ID);

            if (existingEntity != null)
            {
                // Mise à jour
                _mapper.Map(dto, existingEntity); 
                await _repositoryDataSource.UpdateAsync(existingEntity);
            }
            else
            {
                var newEntity = _mapper.Map<QuestionnaireDataSources>(dto);
                await _repositoryDataSource.AddAsync(newEntity);
                existingEntity = newEntity;
            }

            // Sauvegarde en DB
            await _repositoryDataSource.SaveChangesAsync();

            // Retourne le DTO mis à jour
            return _mapper.Map<QuestionnaireDataSourceDTO>(existingEntity);
        }
    }
}
