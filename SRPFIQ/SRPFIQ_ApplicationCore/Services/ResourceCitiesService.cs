using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCities;
using Microsoft.EntityFrameworkCore;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourceCitiesService : IResourceCitiesService
    {
        private readonly IRepositoryCRUD<ResourceCities> _repositoryCRUD;
        private readonly IMapper _mapper;

        public ResourceCitiesService(IRepositoryCRUD<ResourceCities> citiesRepository, IMapper mapper)
        {
            _repositoryCRUD = citiesRepository;
            _mapper = mapper;
        }

        // CREATE
        public async Task<ResourceCitiesDTO> CreateAsync(CreateResourceCitiesDTO dto)
        {
            var resourceCities = _mapper.Map<ResourceCities>(dto);
            await _repositoryCRUD.AddAsync(resourceCities);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<ResourceCitiesDTO>(resourceCities);
        }

        // GET ALL
        public async Task<List<ResourceCitiesDTO>> GetAllAsync()
        {
            var resourceCities = await _repositoryCRUD.GetByCondition(rc => true, rc => rc.Resources).ToListAsync();

            return _mapper.Map<List<ResourceCitiesDTO>>(resourceCities);           
        }

        public async Task<ResourceCitiesDTO?> GetByIdAsync(int id)
        {
            var resourceCities = await _repositoryCRUD.GetByIdAsync(id);

            return _mapper.Map<ResourceCitiesDTO>(resourceCities);
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var resourceCity = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCity is null) return false;
            await _repositoryCRUD.ActivateAsync(resourceCity);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var resourceCity = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCity is null) return false;
            await _repositoryCRUD.DeactivateAsync(resourceCity);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resourceCity = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCity == null) return false;

            await _repositoryCRUD.DeleteAsync(resourceCity);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }
    }
}