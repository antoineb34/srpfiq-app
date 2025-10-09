using Microsoft.AspNetCore.Http.Extensions;
using SRPFIQ_MVC.DTOs.Resources;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using SRPFIQ_MVC.Models.Resources;
using System.Net.Http;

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

        // Récupérer toutes les ressources avec pagination
        public async Task<PaginatedViewModel<ResourceViewModel>> GetAllAsync(int start = 0, int limit = 10)
        {
            _httpContextAccessor.HttpContext.Session.Remove("Service");

            _httpContextAccessor.HttpContext.Session.Remove("Quartier");

            _httpContextAccessor.HttpContext.Session.Remove("Bus");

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

        // Créer une ressource
        public async Task<ResourceViewModel> CreateAsync(ResourceCreateViewModel model)
        {
            return await _apiClient.PostAsync<ResourceCreateViewModel, ResourceViewModel>("api/Resources", model);
        }

        // Mettre à jour une ressource
        public async Task<ResourceViewModel> UpdateAsync(int id, ResourceEditViewModel model)
        {
            return await _apiClient.PostAsync<ResourceEditViewModel, ResourceViewModel>("api/Resources", model);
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


