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

        public async Task<MaternalExperiencesViewModel> GetAllMaternalExperiencesByIdRequestAsync(int idRequest)
        {
            var result = await _apiClient.GetAsync<MaternalExperiencesViewModel>($"api/MaternalExperiences/byRequest/{idRequest}");
            return result;
        }

        public async Task<MaternalExperiencesViewModel?> GetMaternalExperiencesByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MaternalExperiencesViewModel>($"api/MaternalExperiences/{id}");
        }

        public async Task<MaternalExperiencesViewModel> CreateMaternalExperiencesAsync(MaternalExperiencesViewModel MaternalExperiences)
        {
            return await _apiClient.PostAsync<MaternalExperiencesViewModel, MaternalExperiencesViewModel>("api/MaternalExperiences", MaternalExperiences);
        }

        public async Task<MaternalExperiencesViewModel> UpdateMaternalExperiencesAsync(int id, MaternalExperiencesViewModel MaternalExperiences)
        {
            return await _apiClient.PutAsync<MaternalExperiencesViewModel, MaternalExperiencesViewModel>($"api/MaternalExperiences/{id}", MaternalExperiences);
        }

        public async Task DeleteMaternalExperiencesAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/MaternalExperiences/{id}");
        }
    }
}