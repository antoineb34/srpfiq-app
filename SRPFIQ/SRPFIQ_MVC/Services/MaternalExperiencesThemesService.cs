using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Services
{
    public class MaternalExperiencesThemesService : IMaternalExperiencesThemesService
    {
        private readonly IApiClientService _apiClient;

        public MaternalExperiencesThemesService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<MaternalExperiencesThemesViewModel>> GetPreNatalMaternalExperiencesThemesAsync()
        {
            var result = await _apiClient.GetAsync<List<MaternalExperiencesThemesViewModel>>("api/MaternalExperiencesThemes/PreNatal");
            return result ?? [];
        }

        public async Task<List<MaternalExperiencesThemesViewModel>> GetPostNatalMaternalExperiencesThemesAsync()
        {
            var result = await _apiClient.GetAsync<List<MaternalExperiencesThemesViewModel>>("api/MaternalExperiencesThemes/PostNatal");
            return result ?? [];
        }

        public async Task<MaternalExperiencesThemesViewModel?> GetMaternalExperiencesThemesByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MaternalExperiencesThemesViewModel>($"api/MaternalExperiencesThemes/{id}");
        }

        public async Task<MaternalExperiencesThemesViewModel> CreateMaternalExperiencesThemesAsync(MaternalExperiencesThemesViewModel MaternalExperiencesThemes)
        {
            return await _apiClient.PostAsync<MaternalExperiencesThemesViewModel, MaternalExperiencesThemesViewModel>("api/MaternalExperiencesThemes/create", MaternalExperiencesThemes);
        }

        public async Task<MaternalExperiencesThemesViewModel> UpdateMaternalExperiencesThemesAsync(int id, MaternalExperiencesThemesViewModel MaternalExperiencesThemes)
        {
            return await _apiClient.PutAsync<MaternalExperiencesThemesViewModel, MaternalExperiencesThemesViewModel>($"api/MaternalExperiencesThemes/{id}", MaternalExperiencesThemes);
        }

        public async Task DeleteMaternalExperiencesThemesAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/MaternalExperiencesThemes/{id}");
        }

        public async Task<List<MaternalExperiencesThemesViewModel>> GetMaternalExperiencesThemesByIdRequestAsync(int idRequest, bool isPreNatal)
        {
            return await _apiClient.GetAsync < List<MaternalExperiencesThemesViewModel>>($"api/MaternalExperiencesThemes/ByRequest/{idRequest}/{isPreNatal}");
        }
    }
}