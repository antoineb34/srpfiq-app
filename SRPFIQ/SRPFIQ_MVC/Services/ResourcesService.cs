using Microsoft.AspNetCore.Http.Extensions;
using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Services
{
    public class ResourcesService : IResourcesService
    {
        private readonly IApiClientService _apiClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ResourcesService(IApiClientService apiClient, IHttpContextAccessor httpContextAccessor)
        {
            _apiClient = apiClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PaginatedViewModel<ResourceViewModel>> GetAllAsync(int start = 0, int limit = 10)
        {
            var result = await _apiClient.GetAsync<PaginatedViewModel<ResourceViewModel>>($"api/Resources?start={start}&limit={limit}");
            return result ?? new PaginatedViewModel<ResourceViewModel>
            {
                Items = new List<ResourceViewModel>(),
                Start = start,
                Limit = limit,
                TotalCount = 0
            };
        }

        public async Task<PaginatedViewModel<ResourceViewModel>> GetSearchAsync(IFormCollection search, int start = 0, int limit = 10)
        {
            var service = string.IsNullOrEmpty(search["service"]) ? "" : search["service"][0];
            var quartier = string.IsNullOrEmpty(search["quartier"]) ? "" : search["quartier"][0];
            var bus = string.IsNullOrEmpty(search["bus"]) ? "" : search["bus"][0];

            // Ajouter dynamiquement les filtres du formulaire

            _httpContextAccessor.HttpContext.Session.SetString("Service", service);

            _httpContextAccessor.HttpContext.Session.SetString("Quartier", quartier);

            _httpContextAccessor.HttpContext.Session.SetString("Bus", bus);

            var qb = new QueryBuilder
            {
                { "start", start.ToString() },
                { "limit", limit.ToString() }
            };

            foreach (var kvp in search)
            {
                foreach (var val in kvp.Value)
                {
                    qb.Add(kvp.Key, val);
                }
            }
            var url = "api/resources/search" + qb.ToQueryString();

            var result = await _apiClient.GetAsync<PaginatedViewModel<ResourceViewModel>>(url);

            if (result == null)
            {
                return new PaginatedViewModel<ResourceViewModel>
                {
                    Items = Array.Empty<ResourceViewModel>(),
                    Start = start,
                    Limit = limit,
                    TotalCount = 0
                };
            }

            return result;
        }

        // Récupérer une ressource par ID
        public async Task<ResourceViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<ResourceViewModel>($"api/Resources/{id}");
        }

        public async Task<ResourceViewModel> CreateAsync(ResourceCreateViewModel model)
        {
            return await _apiClient.PostAsync<ResourceCreateViewModel, ResourceViewModel>("api/Resources", model);
        }

        public async Task<ResourceViewModel> UpdateAsync(int id, ResourceEditViewModel model)
        {
            var categoryIds = (model.ResourceCategoryIds ?? new List<int>())
                              .Where(x => x > 0)
                              .Distinct()
                              .ToList();

            var hours = (model.BusinessHours ?? new List<ResourceBusinessHoursViewModel>())
                .Select(h => new
                {
                    dayOfWeek = h.DayOfWeek,
                    openingTime = $"{h.OpeningTime:HH\\:mm\\:ss}",
                    closingTime = $"{h.ClosingTime:HH\\:mm\\:ss}"
                })
                .ToList();

            var body = new
            {
                id = model.Id,
                name = model.Name,
                phoneNumber = model.PhoneNumber,
                idResourceCity = model.IdResourceCity,
                address = model.Address,
                busNearby = model.BusNearby,
                resourceCategoryIds = categoryIds,
                businessHours = hours
            };

            await _apiClient.PutAsync<object, object>($"api/Resources/{id}", body);

            var updated = await _apiClient.GetAsync<ResourceViewModel>($"api/Resources/{id}");
            return updated ?? new ResourceViewModel
            {
                Id = model.Id,
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                IdResourceCity = model.IdResourceCity,
                Address = model.Address,
                BusNearby = model.BusNearby,
                ResourceCategories = (categoryIds.Any()
                    ? (await GetAllCategoriesAsync()).Where(c => categoryIds.Contains(c.ID)).ToList()
                    : new List<ResourceCategoriesViewModel>()),
                BusinessHours = model.BusinessHours ?? new List<ResourceBusinessHoursViewModel>()
            };
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/Resources/{id}");
        }

        public async Task<List<ResourceCitiesViewModel>> GetAllCitiesAsync()
        {
            var cities = await _apiClient.GetAsync<List<ResourceCitiesViewModel>>("api/ResourceCities");
            return cities ?? new List<ResourceCitiesViewModel>();
        }

        public async Task<List<ResourceCategoriesViewModel>> GetAllCategoriesAsync()
        {
            var categories = await _apiClient.GetAsync<List<ResourceCategoriesViewModel>>("api/ResourceCategories");
            return categories ?? new List<ResourceCategoriesViewModel>();
        }

        public void ResetSearch()
        {
            _httpContextAccessor.HttpContext.Session.Remove("Service");

            _httpContextAccessor.HttpContext.Session.Remove("Quartier");

            _httpContextAccessor.HttpContext.Session.Remove("Bus");
        }
    }
}



