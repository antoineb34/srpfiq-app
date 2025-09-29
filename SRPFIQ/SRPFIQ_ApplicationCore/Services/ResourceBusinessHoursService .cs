using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourceBusinessHoursService : IResourceBusinessHoursService
    {
        private readonly IRepositoryCRUD<ResourceBusinessHours> _resourceBusinessHoursRepository;
        private readonly IMapper _mapper;

        public ResourceBusinessHoursService(IRepositoryCRUD<ResourceBusinessHours> resourceBusinessHoursRepository, IMapper mapper)
        {
            _resourceBusinessHoursRepository = resourceBusinessHoursRepository;
        }

        // CREATE
        public async Task<ResourceBusinessHoursDTO> CreateAsync(ResourceBusinessHoursDTO dto)
        {
            var resourceBusinessHours = _mapper.Map<ResourceBusinessHours>(dto);

            await _resourceBusinessHoursRepository.AddAsync(resourceBusinessHours);
            await _resourceBusinessHoursRepository.SaveChangesAsync();

            return _mapper.Map<ResourceBusinessHoursDTO>(resourceBusinessHours);
        }

        // GET ALL (avec pagination)
        public async Task<List<ResourceBusinessHoursDTO>> GetAllByResourceAsync(int idResource)
        {
            var query = await _resourceBusinessHoursRepository.GetByCondition(r => r.IdResource == idResource).ToListAsync();

            return _mapper.Map<List<ResourceBusinessHoursDTO>>(query);
        }

        // UPDATE
        public async Task<bool> UpdateAsync(int id, ResourceBusinessHoursDTO dto)
        {
            var resource = await _resourceBusinessHoursRepository.GetByIdAsync(id);
            if (resource == null) return false;

            _mapper.Map(dto, resource);

            // Mettre à jour les catégories
            
            await _resourceBusinessHoursRepository.UpdateAsync(resource);
            await _resourceBusinessHoursRepository.SaveChangesAsync();

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var resource = await _resourceBusinessHoursRepository.GetByIdAsync(id);
            if (resource == null) return false;

            await _resourceBusinessHoursRepository.DeleteAsync(resource);
            await _resourceBusinessHoursRepository.SaveChangesAsync();

            return true;
        }
    }
}

