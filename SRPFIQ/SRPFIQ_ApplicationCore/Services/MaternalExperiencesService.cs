using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.UpdateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
namespace SRPFIQ_ApplicationCore.Services
{
    public class MaternalExperiencesService : IMaternalExperiencesService
    {
        private readonly IRepositoryCRUD<MaternalExperiences> _repositoryCRUD;
        private readonly IMapper _mapper;

        public MaternalExperiencesService(IRepositoryCRUD<MaternalExperiences> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }

        public async Task<MaternalExperiencesDTO> CreateAsync(CreateMaternalExperiencesDTO dto)
        {
            var maternalExperience = _mapper.Map<MaternalExperiences>(dto);
            await _repositoryCRUD.AddAsync(maternalExperience);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MaternalExperiencesDTO>(maternalExperience);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);
            if (maternalExperience == null)
                return false;

            await _repositoryCRUD.DeleteAsync(maternalExperience);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MaternalExperiencesDTO>> GetAllByIdRequestAsync(int idRequest)
        {
            var allMaternalExperiences = await _repositoryCRUD.GetAllAsync();
            var filteredMaternalExperiences = allMaternalExperiences.Where(m => m.IdRequest == idRequest);
            return _mapper.Map<IEnumerable<MaternalExperiencesDTO>>(filteredMaternalExperiences);
        }

        public async Task<MaternalExperiencesDTO?> GetByIdAsync(int id)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);

            if (maternalExperience == null)
                return null;

            return _mapper.Map<MaternalExperiencesDTO>(maternalExperience);
        }

        public async Task<bool> UpdateAsync(int id, UpdateMaternalExperiencesDTO dto)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id, me => me.MaternalExperiencesThemes);
            if (maternalExperience == null)
                return false;

            _mapper.Map(dto, maternalExperience);

            // Supprimer les anciennes associations
            maternalExperience.MaternalExperiencesThemes.Clear();

            // Ajouter les nouvelles associations
            if (dto.MaternalExperiencesThemes != null)
            {
                foreach (var themeId in dto.MaternalExperiencesThemes)
                {
                    var theme = new MaternalExperiencesThemes { ID = themeId.ID };
                    maternalExperience.MaternalExperiencesThemes.Add(theme);
                }
            }

            await _repositoryCRUD.UpdateAsync(maternalExperience);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}