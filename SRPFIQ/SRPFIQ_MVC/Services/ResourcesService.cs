using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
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

        public async Task<List<ResourceViewModel>> GetAllResourcesAsync()
        {
            var result = await _apiClient.GetAsync<List<ResourceViewModel>>("api/Resources");
            return result ?? [];
        }

        public async Task<ResourceViewModel?> GetResourceByIdAsync(int id)
        {
            return await _apiClient.GetAsync<ResourceViewModel>($"api/resources/{id}");
        }

        public async Task<ResourceViewModel> CreateResourceAsync(ResourceViewModel resource)
        {
            return await _apiClient.PostAsync<ResourceViewModel, ResourceViewModel>("api/resources", resource);
        }

        public async Task<ResourceViewModel> UpdateResourceAsync(int id, ResourceViewModel resource)
        {
            return await _apiClient.PutAsync<ResourceViewModel, ResourceViewModel>($"api/resources/{id}", resource);
        }

        public async Task DeleteResourceAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/resources/{id}");
        }
    }
}
