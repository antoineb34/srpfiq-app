using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCategories;
using SRPFIQ_ApplicationCore.DTO.Users;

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

        // CREATE
        public async Task<ResourceCategoriesDTO> CreateAsync(CreateResourceCategoriesDTO dto)
        {
            var resourceCities = _mapper.Map<ResourceCategories>(dto);
            await _repositoryCRUD.AddAsync(resourceCities);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<ResourceCategoriesDTO>(resourceCities);
        }

        // GET ALL (avec pagination)
        public async Task<List<ResourceCategoriesDTO>> GetAllAsync()
        {
            var resourceCities = await _repositoryCRUD.GetByCondition(rc => true, rc => rc.Resources).ToListAsync();

            return _mapper.Map<List<ResourceCategoriesDTO>>(resourceCities);
        }

        public async Task<ResourceCategoriesDTO?> GetByIdAsync(int id)
        {
            var user = await _repositoryCRUD.GetByIdAsync(id);

            return _mapper.Map<ResourceCategoriesDTO>(user);
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var resourceCategory = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCategory is null) return false;
            await _repositoryCRUD.ActivateAsync(resourceCategory);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var resourceCategory = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCategory is null) return false;
            await _repositoryCRUD.DeactivateAsync(resourceCategory);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resourceCategory = await _repositoryCRUD.GetByIdAsync(id);
            if (resourceCategory == null) return false;

            await _repositoryCRUD.DeleteAsync(resourceCategory);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }
    }
}

