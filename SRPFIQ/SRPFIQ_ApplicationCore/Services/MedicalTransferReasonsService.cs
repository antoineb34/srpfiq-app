using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MedicalTransferReasonsDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class MedicalTransferReasonsService : IMedicalTransferReasonsService
    {
        private readonly IRepositoryCRUD<MedicalTransferReasons> _repositoryCRUD;
        private readonly IMapper _mapper;
        public MedicalTransferReasonsService(IRepositoryCRUD<MedicalTransferReasons> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }

        public async Task<MedicalTransferReasonsDTO> CreateAsync(MedicalTransferReasonsDTO dto)
        {
            var medicalTransferReasons = _mapper.Map<MedicalTransferReasons>(dto);
            await _repositoryCRUD.AddAsync(medicalTransferReasons);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MedicalTransferReasonsDTO>(medicalTransferReasons);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var medicalTransferReasons = await _repositoryCRUD.GetByIdAsync(id);
            if (medicalTransferReasons == null)
                return false;

            await _repositoryCRUD.DeleteAsync(medicalTransferReasons);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MedicalTransferReasonsDTO>> GetAllAsync()
        {
            var medicalTransferReasons = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<MedicalTransferReasonsDTO>>(medicalTransferReasons);
        }

        public async Task<MedicalTransferReasonsDTO?> GetByIdAsync(int id)
        {
            var birthPlace = await _repositoryCRUD.GetByIdAsync(id);
            if (birthPlace == null)
                return null;

            return _mapper.Map<MedicalTransferReasonsDTO>(birthPlace);
        }

        public async Task<bool> UpdateAsync(int id, MedicalTransferReasonsDTO dto)
        {
            var birthPlace = await _repositoryCRUD.GetByIdAsync(id);
            if (birthPlace == null)
                return false;

            _mapper.Map(dto, birthPlace);
            await _repositoryCRUD.UpdateAsync(birthPlace);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}