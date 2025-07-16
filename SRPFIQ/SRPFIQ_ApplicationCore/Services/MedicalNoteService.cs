using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.MedicalNotes;

namespace SRPFIQ_ApplicationCore.Services
{
    public class MedicalNotesService : IMedicalNotesService
    {
        private readonly IRepositoryCRUD<MedicalNotes> _repositoryCRUD;
        private readonly IMapper _mapper;
        public MedicalNotesService(IRepositoryCRUD<MedicalNotes> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }

        public async Task<MedicalNotesDTO> CreateAsync(MedicalNotesDTO dto)
        {
            var maternalExperience = _mapper.Map<MedicalNotes>(dto);
            await _repositoryCRUD.AddAsync(maternalExperience);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MedicalNotesDTO>(maternalExperience);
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

        public async Task<IEnumerable<MedicalNotesDTO>> GetAllAsync()
        {
            var MedicalNotes = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<MedicalNotesDTO>>(MedicalNotes);
        }

        public async Task<MedicalNotesDTO?> GetByIdAsync(int id)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);
            if (maternalExperience == null)
                return null;

            return _mapper.Map<MedicalNotesDTO>(maternalExperience);
        }

        public async Task<bool> UpdateAsync(int id, MedicalNotesDTO dto)
        {
            var maternalExperience = await _repositoryCRUD.GetByIdAsync(id);
            if (maternalExperience == null)
                return false;

            _mapper.Map(dto, maternalExperience);
            await _repositoryCRUD.UpdateAsync(maternalExperience);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}