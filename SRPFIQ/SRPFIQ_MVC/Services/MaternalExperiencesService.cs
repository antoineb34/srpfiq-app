using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Services
{
    public class MaternalExperiencesService : IMaternalExperiencesService
    {
        private readonly IApiClientService _apiClient;

        public MaternalExperiencesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<MaternalExperiencesViewModel>> GetAllMaternalExperiencesAsync()
        {
            var result = await _apiClient.GetAsync<List<MaternalExperiencesViewModel>>("api/MaternalExperiences");
            return result ?? [];
        }

        public async Task<MaternalExperiencesViewModel?> GetMaternalExperiencesByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MaternalExperiencesViewModel>($"api/MaternalExperiences/details/{id}");
        }

        public async Task<MaternalExperiencesViewModel> CreateMaternalExperiencesAsync(MaternalExperiencesViewModel MaternalExperiences)
        {
            return await _apiClient.PostAsync<MaternalExperiencesViewModel, MaternalExperiencesViewModel>("api/MaternalExperiences/create", MaternalExperiences);
        }

        public async Task<MaternalExperiencesViewModel> UpdateMaternalExperiencesAsync(int id, MaternalExperiencesViewModel MaternalExperiences)
        {
            return await _apiClient.PutAsync<MaternalExperiencesViewModel, MaternalExperiencesViewModel>($"api/MaternalExperiences/edit/{id}", MaternalExperiences);
        }

        public async Task DeleteMaternalExperiencesAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/MaternalExperiences/delete/{id}");
        }
    }
}
