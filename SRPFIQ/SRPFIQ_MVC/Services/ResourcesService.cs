using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;

namespace SRPFIQ_MVC.Services
{
    public class ResourcesService : IResourcesService
    {
        private readonly IApiClientService _apiClient;

        public ResourcesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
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
    }
}



