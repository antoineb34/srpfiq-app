using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Services
{
    public class MedicalTransferReasonsService : IMedicalTransferReasonsService
    {
        private readonly IApiClientService _apiClient;

        public MedicalTransferReasonsService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<MedicalTransferReasonsViewModel>> GetMedicalTransferReasonsAsync()
        {
            var result = await _apiClient.GetAsync<List<MedicalTransferReasonsViewModel>>("api/MedicalTransferReasons");
            return result ?? [];
        }

        public async Task<MedicalTransferReasonsViewModel?> GetMedicalTransferReasonsByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MedicalTransferReasonsViewModel>($"api/MedicalTransferReasons/{id}");
        }

        public async Task<MedicalTransferReasonsViewModel> CreateMedicalTransferReasonsAsync(MedicalTransferReasonsViewModel MedicalTransferReasons)
        {
            return await _apiClient.PostAsync<MedicalTransferReasonsViewModel, MedicalTransferReasonsViewModel>("api/MedicalTransferReasons/create", MedicalTransferReasons);
        }

        public async Task<MedicalTransferReasonsViewModel> UpdateMedicalTransferReasonsAsync(int id, MedicalTransferReasonsViewModel MedicalTransferReasons)
        {
            return await _apiClient.PutAsync<MedicalTransferReasonsViewModel, MedicalTransferReasonsViewModel>($"api/MedicalTransferReasons/{id}", MedicalTransferReasons);
        }

        public async Task DeleteMedicalTransferReasonsAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/MedicalTransferReasons/{id}");
        }
    }
}
