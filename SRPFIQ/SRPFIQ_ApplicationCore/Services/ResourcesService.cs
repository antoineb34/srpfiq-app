using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AutoMapper.QueryableExtensions;
using SRPFIQ_ApplicationCore.DTO.Requests;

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

        public async Task<ResourcesDTO> CreateAsync(ResourcesDTO dto)
        {
            var resource = _mapper.Map<Resources>(dto);

            if (dto.ResourceCategoryIds != null && dto.ResourceCategoryIds.Any())
            {
                var categories = await _categoriesRepository.Query()
                    .Where(c => dto.ResourceCategoryIds.Contains(c.ID))
                    .ToListAsync();

                resource.ResourceCategories = categories;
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


        public async Task<PaginatedResponse<ResourcesDTO>> GetAllAsync(int start, int limit)
        {
            var totalCount = await _resourcesRepository.GetByCondition(r => true).CountAsync();

            var query = _resourcesRepository.GetByCondition(
                r => true,
                r => r.City,
                r => r.ResourceCategories,
                r => r.BusinessHours
            ).AsNoTracking();

            //Pagination des résultats
            var baseQuery = query
            .ProjectTo<ResourcesDTO>(_mapper.ConfigurationProvider);

            var pageData = await baseQuery
                .OrderBy(r => r.ID)
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResponse<ResourcesDTO>
            {
                Items = pageData,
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
                .Include(r => r.BusinessHours)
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

        public async Task<ResourcesDTO?> GetByIdAsync(int id)
        {
            var resource = await _resourcesRepository.Query()
                .Include(r => r.City)
                .Include(r => r.ResourceCategories)
                .Include(r => r.BusinessHours)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (resource == null)
                return null;

            return _mapper.Map<ResourcesDTO>(resource);
        }

        public async Task<bool> UpdateAsync(int id, ResourcesDTO dto)
        {
            var resource = await _resourcesRepository.Query()
                .Include(r => r.ResourceCategories)
                .Include(r => r.BusinessHours)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (resource == null) return false;

            resource.Name = dto.Name;
            resource.PhoneNumber = dto.PhoneNumber;
            resource.IdResourceCity = dto.IdResourceCity;
            resource.Address = dto.Address;
            resource.BusNearby = dto.BusNearby;

            var newCategoryIds = dto.ResourceCategoryIds ?? new List<int>();
            if (newCategoryIds.Any())
            {
                var categories = await _categoriesRepository.Query()
                    .Where(c => newCategoryIds.Contains(c.ID))
                    .ToListAsync();

                resource.ResourceCategories = categories;
            }
            else
            {
                resource.ResourceCategories.Clear();
            }

            resource.BusinessHours.Clear();

            if (dto.BusinessHours != null && dto.BusinessHours.Any())
            {
                foreach (var bh in dto.BusinessHours)
                {
                    var entity = _mapper.Map<ResourceBusinessHours>(bh);
                    entity.IdResource = resource.ID;
                    resource.BusinessHours.Add(entity);
                }
            }

            await _resourcesRepository.UpdateAsync(resource);
            await _resourcesRepository.SaveChangesAsync();

            return true;
        }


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

