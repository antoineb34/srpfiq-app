using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class MaternalExperiencesThemesService : IMaternalExperiencesThemesService
    {
        private readonly IRepositoryCRUD<MaternalExperiencesThemes> _repositoryCRUD;
        private readonly IRepositoryCRUD<MaternalExperiences_MaternalExperiencesThemes> _repositoryTablePivot;
        private readonly IMapper _mapper;
        public MaternalExperiencesThemesService(IRepositoryCRUD<MaternalExperiencesThemes> repository, IRepositoryCRUD<MaternalExperiences_MaternalExperiencesThemes> tablePivot, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _repositoryTablePivot = tablePivot;
            _mapper = mapper;
        }

        public async Task<MaternalExperiencesThemesDTO> CreateAsync(MaternalExperiencesThemesDTO dto)
        {
            var maternalExperience = _mapper.Map<MaternalExperiencesThemes>(dto);
            await _repositoryCRUD.AddAsync(maternalExperience);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MaternalExperiencesThemesDTO>(maternalExperience);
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

        public async Task<IEnumerable<MaternalExperiencesThemesDTO>> GetAllAsync()
        {
            var maternalExperiencesThemes = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<MaternalExperiencesThemesDTO>>(maternalExperiencesThemes);
        }
        
        public async Task<IEnumerable<MaternalExperiencesThemesDTO>> GetPostNatalAsync()
        {
            var maternalExperiencesThemes = await _repositoryCRUD.GetAllAsync();
            var postNatalMaternalExperiencesThemes = maternalExperiencesThemes.Where(m => !m.IsPrenatal);
            return _mapper.Map<IEnumerable<MaternalExperiencesThemesDTO>>(postNatalMaternalExperiencesThemes);
        }

        public async Task<IEnumerable<MaternalExperiencesThemesDTO>> GetPreNatalAsync()
        {
            var maternalExperiencesThemes = await _repositoryCRUD.GetAllAsync();
            var preNatalMaternalExperiencesThemes = maternalExperiencesThemes.Where(m => m.IsPrenatal);
            return _mapper.Map<IEnumerable<MaternalExperiencesThemesDTO>>(preNatalMaternalExperiencesThemes);
        }

        public async Task<MaternalExperiencesThemesDTO?> GetByIdAsync(int id)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);
            if (maternalExperience == null)
                return null;

            return _mapper.Map<MaternalExperiencesThemesDTO>(maternalExperience);
        }

        public async Task<bool> UpdateAsync(int id, MaternalExperiencesThemesDTO dto)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);
            if (maternalExperience == null)
                return false;

            _mapper.Map(dto, maternalExperience);
            await _repositoryCRUD.UpdateAsync(maternalExperience);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<MaternalExperiencesThemes?> GetEntityByIdAsync(int id)
        {
            return await _repositoryCRUD.GetByIdAsync(id);
        }

        public async Task<List<MaternalExperiencesThemesDTO>> GetAllByIdRequestAsync(int idRequest, bool isPreNatal)
        {
            var maternalExperiencesThemes = await _repositoryTablePivot.GetByCondition(
                m => m.MaternalExperience.IdRequest == idRequest
                    && m.MaternalExperiencesThemes.IsPrenatal == isPreNatal,
                m => m.MaternalExperience,
                m => m.MaternalExperiencesThemes
            ).ToListAsync();

            return _mapper.Map<List<MaternalExperiencesThemesDTO>>(maternalExperiencesThemes);
        }
    }
}