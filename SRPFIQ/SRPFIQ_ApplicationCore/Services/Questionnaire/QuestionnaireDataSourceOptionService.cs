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
    public class QuestionnaireDataSourceOptionService : IQuestionnaireDataSourceOption
    {
        private readonly IRepositoryCRUD<QuestionnaireDataSourceOptions> _optionsRepository;
        private readonly IRepositoryCRUD<QuestionnaireDataSources> _repositoryDataSource;
        private readonly IMapper _mapper;

        public QuestionnaireDataSourceOptionService(IRepositoryCRUD<QuestionnaireDataSourceOptions> optionsRepository, IRepositoryCRUD<QuestionnaireDataSources> repositoryDataSource, IMapper mapper)
        {
            _optionsRepository = optionsRepository;
            _repositoryDataSource = repositoryDataSource;
            _mapper = mapper;
        }

        public async Task<bool> ActiverOptionAsync(int optionId)
        {
            if (optionId <= 0)
                throw new ArgumentException("L'ID de l'option doit être valide.", nameof(optionId));

            var option = await _optionsRepository.GetByIdAsync(optionId);
            if (option == null)
                return false;

            option.Active = true;

            await _optionsRepository.UpdateAsync(option);
            await _optionsRepository.SaveChangesAsync();

            return true;
        }

        public async Task<QuestionnaireDataSourceOptionsDto> AddOptionAsync(int dataSourceId, string displayName)
        {
            if (dataSourceId <= 0)
                throw new ArgumentException("L'ID de la source de données doit être valide.", nameof(dataSourceId));

            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("Le nom d'affichage est requis.", nameof(displayName));

            // Vérifie si la DataSource existe
            var dataSource = await _repositoryDataSource.GetByIdAsync(dataSourceId);
            if (dataSource == null)
                throw new InvalidOperationException($"Aucune source de données trouvée avec l'ID {dataSourceId}");

            // Création de l'option
            var option = new QuestionnaireDataSourceOptionsDto
            {
                IdQuestionnaireDataSource = dataSourceId,
                DisplayText = displayName,
                Active = true, // Par défaut active
            };
            var entity = _mapper.Map<QuestionnaireDataSourceOptions>(option);
            await _optionsRepository.AddAsync(entity);
            await _optionsRepository.SaveChangesAsync();

            return option;
        }

        public async Task<bool> DesactiverOptionAsync(int optionId)
        {
            if (optionId <= 0)
                throw new ArgumentException("L'ID de l'option doit être valide.", nameof(optionId));

            var option = await _optionsRepository.GetByIdAsync(optionId);
            if (option == null)
                return false;

            option.Active = false;

            await _optionsRepository.UpdateAsync(option);
            await _optionsRepository.SaveChangesAsync();

            return true;
        }

        public async Task<List<QuestionnaireDataSourceOptions>> GetDataSourceOptionsAsync()
        {
            var dataSourceOptions = await _optionsRepository.GetAllAsync();
            if (dataSourceOptions == null || !dataSourceOptions.Any())
            {
                return new List<QuestionnaireDataSourceOptions>();
            }
            var result = new List<QuestionnaireDataSourceOptions>();
            return result;
        }
    }
}
