using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Services
{
    public class BirthPlacesService : IBirthPlacesService
    {
        private readonly IApiClientService _apiClient;

        public BirthPlacesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<BirthPlacesViewModel>> GetBirthPlacesAsync()
        {
            var result = await _apiClient.GetAsync<List<BirthPlacesViewModel>>("api/BirthPlaces");
            return result ?? [];
        }

        public async Task<BirthPlacesViewModel?> GetBirthPlacesByIdAsync(int id)
        {
            return await _apiClient.GetAsync<BirthPlacesViewModel>($"api/BirthPlaces/{id}");
        }

        public async Task<BirthPlacesViewModel> CreateBirthPlacesAsync(BirthPlacesViewModel BirthPlaces)
        {
            return await _apiClient.PostAsync<BirthPlacesViewModel, BirthPlacesViewModel>("api/BirthPlaces/create", BirthPlaces);
        }

        public async Task<BirthPlacesViewModel> UpdateBirthPlacesAsync(int id, BirthPlacesViewModel BirthPlaces)
        {
            return await _apiClient.PutAsync<BirthPlacesViewModel, BirthPlacesViewModel>($"api/BirthPlaces/{id}", BirthPlaces);
        }

        public async Task DeleteBirthPlacesAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/BirthPlaces/{id}");
        }
    }
}
