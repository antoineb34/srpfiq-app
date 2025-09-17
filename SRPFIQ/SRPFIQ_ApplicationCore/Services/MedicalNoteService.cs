using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MedicalNotes;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesCreate;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesUpdate;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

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

        public async Task<MedicalNotesDTO> CreateAsync(CreateMedicalNotesDTO dto)
        {
            var medicalNote = _mapper.Map<MedicalNotes>(dto);
            await _repositoryCRUD.AddAsync(medicalNote);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MedicalNotesDTO>(medicalNote);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var medicalNote = await _repositoryCRUD.GetByIdAsync(id);
            if (medicalNote == null)
                return false;

            await _repositoryCRUD.DeleteAsync(medicalNote);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MedicalNotesDTO>> GetAllByIdRequestAsync(int idRequest)
        {
            var filteredMedicalNotes = await _repositoryCRUD.GetByConditionAsync(m => m.IdRequest == idRequest);
            var orderedFilteredMedicalNotes =filteredMedicalNotes.OrderBy(m => m.EventDate);
            return _mapper.Map<IEnumerable<MedicalNotesDTO>>(orderedFilteredMedicalNotes ?? Enumerable.Empty<MedicalNotes>());
        }

        public async Task<MedicalNotesDTO?> GetByIdAsync(int id)
        {
            var medicalNote = await _repositoryCRUD.GetByIdAsync(id);
            if (medicalNote == null)
                return null;

            return _mapper.Map<MedicalNotesDTO>(medicalNote);
        }

        public async Task<bool> UpdateAsync(int id, UpdateMedicalNotesDTO dto)
        {
            var medicalNote = await _repositoryCRUD.GetByIdAsync(id);
            if (medicalNote == null)
                return false;

            _mapper.Map(dto, medicalNote);
            await _repositoryCRUD.UpdateAsync(medicalNote);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}