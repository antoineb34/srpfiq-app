using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Resources;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourcesService : IResourcesService
    {
        private readonly IRepositoryCRUD<Resources> _repositoryCRUD;
        private readonly IMapper _mapper;

        public ResourcesService(IRepositoryCRUD<Resources> repository, IMapper mapper)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
        }

        public async Task<ResourcesDTO> CreateAsync(ResourcesDTO dto)
        {
            var resource = _mapper.Map<Resources>(dto);
            await _repositoryCRUD.AddAsync(resource);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<ResourcesDTO>(resource);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resource = await _repositoryCRUD.GetByIdAsync(id);
            if (resource == null)
                return false;

            await _repositoryCRUD.DeleteAsync(resource);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ResourcesDTO>> GetAllAsync()
        {
            var resources = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<ResourcesDTO>>(resources);
        }

        public async Task<ResourcesDTO?> GetByIdAsync(int id)
        {
            var resource = await _repositoryCRUD.GetByIdAsync(id);
            if (resource == null)
                return null;

            return _mapper.Map<ResourcesDTO>(resource);
        }

        public async Task<bool> UpdateAsync(int id, ResourcesDTO dto)
        {
            var resource = await _repositoryCRUD.GetByIdAsync(id);
            if (resource == null)
                return false;

            _mapper.Map(dto, resource);
            await _repositoryCRUD.UpdateAsync(resource);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}
