using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourceCategoriesService : IResourceCategoriesService
    {
        private readonly IRepositoryCRUD<ResourceCategories> _repositoryCRUD;
        private readonly IMapper _mapper;

        public ResourceCategoriesService(IRepositoryCRUD<ResourceCategories> categoriesRepository, IMapper mapper)
        {
            _repositoryCRUD = categoriesRepository;
            _mapper = mapper;
        }

        // 🔹 CREATE
        public async Task<ResourceCategoriesDTO> CreateAsync(ResourceCategoriesDTO dto)
        {
            var resourceCities = _mapper.Map<ResourceCategories>(dto);
            await _repositoryCRUD.AddAsync(resourceCities);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<ResourceCategoriesDTO>(resourceCities);
        }

        // 🔹 GET ALL (avec pagination)
        public async Task<List<ResourceCategoriesDTO>> GetAllAsync()
        {
            var resourceCities = await _repositoryCRUD.GetAllAsync();

            return _mapper.Map<List<ResourceCategoriesDTO>>(resourceCities);
        }
    }
}

