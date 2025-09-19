using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Resources;
using System.Net.Http;

namespace SRPFIQ_MVC.Services
{
    public class ResourcesService : IResourcesService
    {
        private readonly IApiClientService _apiClient;

        public ResourcesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        // Récupérer toutes les ressources avec pagination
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

        // Récupérer une ressource par ID
        public async Task<ResourceViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<ResourceViewModel>($"api/Resources/{id}");
        }

        // Créer une ressource
        public async Task<ResourceViewModel> CreateAsync(ResourceCreateViewModel model)
        {
            return await _apiClient.PostAsync<ResourceCreateViewModel, ResourceViewModel>("api/Resources", model);
        }

        // Mettre à jour une ressource
        public async Task<ResourceViewModel> UpdateAsync(int id, ResourceViewModel model)
        {
            var result = await _apiClient.PutAsync<ResourceViewModel, ResourceViewModel>(
                $"api/Resources/{id}",
                model
            );

            return result;
        }

        // Supprimer une ressource
        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/Resources/{id}");
        }

        // Récupérer toutes les villes
        public async Task<List<ResourceCitiesViewModel>> GetAllCitiesAsync()
        {
            var cities = await _apiClient.GetAsync<List<ResourceCitiesViewModel>>("api/ResourceCities");
            return cities ?? new List<ResourceCitiesViewModel>();
        }

        // Récupérer toutes les catégories
        public async Task<List<ResourceCategoriesViewModel>> GetAllCategoriesAsync()
        {
            var categories = await _apiClient.GetAsync<List<ResourceCategoriesViewModel>>("api/ResourceCategories");
            return categories ?? new List<ResourceCategoriesViewModel>();
        }
    }
}


