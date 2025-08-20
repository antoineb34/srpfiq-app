using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.BirthPlacesDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class BirthPlacesService : IBirthPlacesService
    {
        private readonly IRepositoryCRUD<BirthPlaces> _repositoryCRUD;
        private readonly IMapper _mapper;
        public BirthPlacesService(IRepositoryCRUD<BirthPlaces> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }

        public async Task<BirthPlacesDTO> CreateAsync(BirthPlacesDTO dto)
        {
            var birthPlaces = _mapper.Map<BirthPlaces>(dto);
            await _repositoryCRUD.AddAsync(birthPlaces);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<BirthPlacesDTO>(birthPlaces);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var birthPlaces = await _repositoryCRUD.GetByIdAsync(id);
            if (birthPlaces == null)
                return false;

            await _repositoryCRUD.DeleteAsync(birthPlaces);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<BirthPlacesDTO>> GetAllAsync()
        {
            var birthPlaces = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<BirthPlacesDTO>>(birthPlaces);
        }

        public async Task<BirthPlacesDTO?> GetByIdAsync(int id)
        {
            var birthPlace = await _repositoryCRUD.GetByIdAsync(id);
            if (birthPlace == null)
                return null;

            return _mapper.Map<BirthPlacesDTO>(birthPlace);
        }

        public async Task<bool> UpdateAsync(int id, BirthPlacesDTO dto)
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