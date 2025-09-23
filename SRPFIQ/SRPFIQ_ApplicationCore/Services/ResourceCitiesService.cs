using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using AutoMapper;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourceCitiesService : IResourceCitiesService
    {
        private readonly IRepositoryCRUD<ResourceCities> _repositoryCRUD;
        private readonly IMapper _mapper;

        public ResourceCitiesService(
            IRepositoryCRUD<ResourceCities> citiesRepository,
            IMapper mapper)
        {
            _repositoryCRUD = citiesRepository;
            _mapper = mapper;
        }

        // CREATE
        public async Task<ResourceCitiesDTO> CreateAsync(ResourceCitiesDTO dto)
        {
            var resourceCities = _mapper.Map<ResourceCities>(dto);
            await _repositoryCRUD.AddAsync(resourceCities);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<ResourceCitiesDTO>(resourceCities);
        }

        // GET ALL
        public async Task<List<ResourceCitiesDTO>> GetAllAsync()
        {
            var resourceCities = await _repositoryCRUD.GetAllAsync();

            return _mapper.Map<List<ResourceCitiesDTO>>(resourceCities);           
        }
    }
}

