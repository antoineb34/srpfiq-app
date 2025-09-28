using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;
using System.Net.Http;

namespace SRPFIQ_MVC.Services
{
    public class ResourceCitiesService : IResourceCitiesService
    {
        private readonly IApiClientService _apiClient;

        public ResourceCitiesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        // Récupérer toutes les ressources avec pagination
        public async Task<List<ResourceCitiesViewModel>> GetAllAsync()
        {
            var result = await _apiClient.GetAsync<List<ResourceCitiesViewModel>>($"api/ResourceCities");
            return result ?? new List<ResourceCitiesViewModel>();
        }

        // Créer une ressource
        public async Task<ResourceCitiesViewModel> CreateAsync(ResourceCitiesViewModel model)
        {
            return await _apiClient.PostAsync<ResourceCitiesViewModel, ResourceCitiesViewModel>("api/ResourceCities", model);
        }
        public async Task<bool> ActivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/ResourceCities/{id}/activate", new { });

        public async Task<bool> DeactivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/ResourceCities/{id}/deactivate", new { });
        public async Task<bool> DeleteAsync(int id)
        {
           return await _apiClient.DeleteAsync($"api/ResourceCities/{id}");
        }
    }
}


