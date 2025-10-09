using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace SRPFIQ_ApplicationCore.Services
{
    public class ResourcesService : IResourcesService
    {
        private readonly IRepositoryCRUD<Resources> _resourcesRepository;
        private readonly IRepositoryCRUD<ResourceCities> _citiesRepository;
        private readonly IRepositoryCRUD<ResourceCategories> _categoriesRepository;
        private readonly IMapper _mapper;

        public ResourcesService(
            IRepositoryCRUD<Resources> resourcesRepository,
            IRepositoryCRUD<ResourceCities> citiesRepository,
            IRepositoryCRUD<ResourceCategories> categoriesRepository,
            IMapper mapper)
        {
            _resourcesRepository = resourcesRepository;
            _citiesRepository = citiesRepository;
            _categoriesRepository = categoriesRepository;
            _mapper = mapper;
        }

        // CREATE
        public async Task<ResourcesDTO> CreateAsync(ResourcesDTO dto)
        {
            var resource = _mapper.Map<Resources>(dto);

            if (dto.ResourceCategoryIds.HasValue)
            {
                var category = await _categoriesRepository.GetByIdAsync(dto.ResourceCategoryIds.Value);
                if (category != null)
                {
                    resource.ResourceCategories = new List<ResourceCategories> { category };
                }
            }
            if (dto.BusinessHours != null && dto.BusinessHours.Any())
            {
                resource.BusinessHours = dto.BusinessHours
                .Select(b => _mapper.Map<ResourceBusinessHours>(b))
                .ToList();
            }
            await _resourcesRepository.AddAsync(resource);
            await _resourcesRepository.SaveChangesAsync();

            return _mapper.Map<ResourcesDTO>(resource);
        }

        // GET ALL (avec pagination)
        public async Task<PaginatedResponse<ResourcesDTO>> GetAllAsync(int start, int limit)
        {
            var query = _resourcesRepository.Query().AsNoTracking()
                         .Include(r => r.City)
                         .Include(r => r.ResourceCategories)
                         .Include(r => r.BusinessHours);

            var totalCount = await query.CountAsync();

            var pageData = await query
                .OrderBy(r => r.ID)
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            var dtos = _mapper.Map<List<ResourcesDTO>>(pageData);

            return new PaginatedResponse<ResourcesDTO>
            {
                Items = dtos,
                TotalCount = totalCount,
                Start = start,
                Limit = limit
            };
        }

        public async Task<PaginatedResponse<ResourcesDTO>> GetSearchAsync(int start, int limit, Dictionary<string, string[]> search)
        {              
            var query = _resourcesRepository.GetByCondition(
              r => true,
              r => r.City,
              r => r.ResourceCategories,
              r => r.BusinessHours
          );
            if (search.ContainsKey("service") && !string.IsNullOrWhiteSpace(search["service"][0]))
                query = query.Where(r => r.ResourceCategories.Any(c => c.ID.ToString() == search["service"][0]));

            if (search.ContainsKey("quartier") && !string.IsNullOrWhiteSpace(search["quartier"][0]))
                query = query.Where(r => r.City != null && r.City.ID.ToString() == search["quartier"][0]);

            if (search.ContainsKey("bus") && !string.IsNullOrWhiteSpace(search["bus"][0]))
                query = query.Where(r => r.BusNearby != null && r.BusNearby.Contains(search["bus"][0]));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(r=>r.ID)
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<ResourcesDTO>
            {
                Items = _mapper.Map<List<ResourcesDTO>>(items),
                TotalCount = totalCount,
                Start = start,
                Limit = limit
            };
        }

        public async Task<PaginatedResponse<ResourcesDTO>> GetFilteredAsync(string? service, string? quartier, string? bus, int start, int limit)
        {
            var query = _resourcesRepository.Query()
                .AsNoTracking()
                .Include(r => r.City)
                .Include(r => r.ResourceCategories)
                .Include(r => r.BusinessHours) // si tu veux les horaires aussi
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(service))
                query = query.Where(r => r.ResourceCategories.Any(c => c.Name == service));

            if (!string.IsNullOrWhiteSpace(quartier))
                query = query.Where(r => r.City != null && r.City.Name == quartier);

            if (!string.IsNullOrWhiteSpace(bus))
                query = query.Where(r => r.BusNearby != null && r.BusNearby.Contains(bus));

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<ResourcesDTO>
            {
                Items = _mapper.Map<List<ResourcesDTO>>(items),
                TotalCount = totalCount,
                Start = start,
                Limit = limit
            };
        }

        // 🔹 GET BY ID (détails d'une ressource)
        public async Task<ResourcesDTO?> GetByIdAsync(int id)
        {
            var resource = await _resourcesRepository.Query()
                .Include(r => r.City)
                .Include(r => r.ResourceCategories)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (resource == null)
                return null;

            return _mapper.Map<ResourcesDTO>(resource);
        }

        // 🔹 UPDATE
        public async Task<bool> UpdateAsync(int id, ResourcesDTO dto)
        {
            var resource = await _resourcesRepository.GetByIdAsync(id);
            if (resource == null) return false;

            _mapper.Map(dto, resource);

            // Mettre à jour les catégories
            

            await _resourcesRepository.UpdateAsync(resource);
            await _resourcesRepository.SaveChangesAsync();

            return true;
        }

        // 🔹 DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var resource = await _resourcesRepository.GetByIdAsync(id);
            if (resource == null) return false;

            await _resourcesRepository.DeleteAsync(resource);
            await _resourcesRepository.SaveChangesAsync();

            return true;
        }
    }
}

