using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;
using System.Net.Http;

namespace SRPFIQ_MVC.Services
{
    public class ResourceCategoriesService : IResourceCategoriesService
    {
        private readonly IApiClientService _apiClient;

        public ResourceCategoriesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        // Récupérer toutes les ressources avec pagination
        public async Task<List<ResourceCategoriesViewModel>> GetAllAsync()
        {
            var result = await _apiClient.GetAsync<List<ResourceCategoriesViewModel>>($"api/ResourceCategories");
            return result ?? new List<ResourceCategoriesViewModel>();
        }

        // Créer une ressource
        public async Task<ResourceCategoriesViewModel> CreateAsync(ResourceCategoriesViewModel model)
        {
            return await _apiClient.PostAsync<ResourceCategoriesViewModel, ResourceCategoriesViewModel>("api/ResourceCategories", model);
        }

        // Récupérer toutes les catégories
        public async Task<List<ResourceCategoriesViewModel>> GetAllCategoriesAsync()
        {
            var categories = await _apiClient.GetAsync<List<ResourceCategoriesViewModel>>("api/ResourceCategories");
            return categories ?? new List<ResourceCategoriesViewModel>();
        }

        public async Task<bool> ActivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/ResourceCategories/{id}/activate", new { });

        public async Task<bool> DeactivateAsync(int id)
            => await _apiClient.PatchAsync<object, bool>($"api/ResourceCategories/{id}/deactivate", new { });

        public async Task<bool> DeleteAsync(int id)
        {
            return await _apiClient.DeleteAsync($"api/ResourceCategories/{id}");
        }
    }
}


