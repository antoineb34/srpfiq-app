using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Resources;
using SRPFIQ_MVC.Models.Pagination;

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
            var url = $"api/Resources?start={start}&limit={limit}";

            var result = await _apiClient.GetAsync<PaginatedViewModel<ResourceViewModel>>(url);

            if (result == null)
            {
                return new PaginatedViewModel<ResourceViewModel>
                {
                    Items = [],
                    CurrentPage = 1,
                    PageSize = limit,
                    TotalItems = 0
                };
            }

            return result;
        }

        public async Task<ResourceViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<ResourceViewModel>($"api/resources/{id}");
        }

        public async Task<ResourceViewModel> CreateAsync(ResourceViewModel resource)
        {
            return await _apiClient.PostAsync<ResourceViewModel, ResourceViewModel>("api/resources", resource);
        }

        public async Task<ResourceViewModel> UpdateAsync(int id, ResourceViewModel resource)
        {
            return await _apiClient.PutAsync<ResourceViewModel, ResourceViewModel>($"api/resources/{id}", resource);
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/resources/{id}");
        }
    }
}
