using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.DTO.UpdateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using System.Linq;
namespace SRPFIQ_ApplicationCore.Services
{
    public class MaternalExperiencesService : IMaternalExperiencesService
    {
        private readonly IRepositoryCRUD<MaternalExperiences> _repositoryCRUD;
        private readonly IMapper _mapper;
        private readonly IMaternalExperiencesThemesService _maternalExperiencesThemesService;

        public MaternalExperiencesService(IRepositoryCRUD<MaternalExperiences> repository, IMapper mapper, IMaternalExperiencesThemesService maternalExperiencesThemesService)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
            _maternalExperiencesThemesService = maternalExperiencesThemesService;
        }

        public async Task<MaternalExperiencesDTO> CreateAsync(CreateMaternalExperiencesDTO dto)
        {
            var maternalExperience = _mapper.Map<MaternalExperiences>(dto);
            await _repositoryCRUD.AddAsync(maternalExperience);
            await _repositoryCRUD.SaveChangesAsync();
            
            var idsToAdd = dto.MaternalExperiencesThemes?.Select(t => t.ID).ToList() ?? new List<int>();

            foreach (var idToAdd in idsToAdd)
            {
                var link = new MaternalExperiences_MaternalExperiencesThemes
                {
                    IdMaternalExperiences = maternalExperience.ID,
                    IdMaternalExperiencesThemes = idToAdd
                };

                if (maternalExperience.MaternalExperiences_MaternalExperiencesThemes == null)
                {
                    maternalExperience.MaternalExperiences_MaternalExperiencesThemes = new List<MaternalExperiences_MaternalExperiencesThemes>();
                }

                maternalExperience.MaternalExperiences_MaternalExperiencesThemes.Add(link);
            }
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

        public async Task<MaternalExperiencesDTO> GetAllByIdRequestAsync(int idRequest)
        {
            var filteredMaternalExperiences = await _repositoryCRUD.GetByConditionAsync(m => m.IdRequest == idRequest);
            var firstFilteredMaternalExperiences = filteredMaternalExperiences.FirstOrDefault(); ;
            return _mapper.Map<MaternalExperiencesDTO>(firstFilteredMaternalExperiences);
        }

        public async Task<MaternalExperiencesDTO?> GetByIdAsync(int id)
        {
            var maternalExperience = await _repositoryCRUD.Query<MaternalExperiences>()
             .Include(me => me.MaternalExperiences_MaternalExperiencesThemes)
             .ThenInclude(link => link.MaternalExperiencesThemes)
             .FirstOrDefaultAsync(me => me.ID == id);

            if (maternalExperience == null)
                return null;

            return maternalExperience == null ? null : _mapper.Map<MaternalExperiencesDTO>(maternalExperience);

        }

        public async Task<bool> UpdateAsync(int id, UpdateMaternalExperiencesDTO dto)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id, me => me.MaternalExperiences_MaternalExperiencesThemes);
            if (maternalExperience == null)
                return false;

            var IdsEnBdd = await _repositoryCRUD.Query()
                .Include(me => me.MaternalExperiences_MaternalExperiencesThemes)
                .Where(me => me.ID == id)
                .SelectMany(me => me.MaternalExperiences_MaternalExperiencesThemes)
                .Select(theme => theme.IdMaternalExperiencesThemes)
                .ToListAsync();

            var IdsSelectionnes = dto.MaternalExperiencesThemes
                .Select(t => t.ID)
                .ToList();

            _mapper.Map(dto, maternalExperience);

            var idsToAdd = IdsSelectionnes.Except(IdsEnBdd).ToList();
            var idsToRemove = IdsEnBdd.Except(IdsSelectionnes).ToList();


            foreach (var idToAdd in idsToAdd)
            {
                var link = new MaternalExperiences_MaternalExperiencesThemes
                {
                    IdMaternalExperiences = maternalExperience.ID,
                    IdMaternalExperiencesThemes = idToAdd
                };
                maternalExperience.MaternalExperiences_MaternalExperiencesThemes.Add(link);
            }

            foreach (var idToRemove in idsToRemove)
            {
                var themeToRemove = maternalExperience.MaternalExperiences_MaternalExperiencesThemes
                    .FirstOrDefault(t => t.IdMaternalExperiencesThemes == idToRemove);

                if (themeToRemove != null)
                {
                    maternalExperience.MaternalExperiences_MaternalExperiencesThemes.Remove(themeToRemove);
                }
            }


            await _repositoryCRUD.UpdateAsync(maternalExperience);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}