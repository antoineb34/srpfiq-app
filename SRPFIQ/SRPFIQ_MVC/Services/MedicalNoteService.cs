using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.Services
{
    public class MedicalNoteService : IMedicalNoteService
    {
        private readonly IApiClientService _apiClient;

        public MedicalNoteService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<MedicalNotesViewModel>> GetAllMedicalNotesByIdRequestAsync(int idRequest)
        {
            var result = await _apiClient.GetAsync<List<MedicalNotesViewModel>>($"api/MedicalNotes/ByRequest/{idRequest}");
            return result ?? [];
        }

        public async Task<MedicalNotesViewModel?> GetMedicalNotesByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MedicalNotesViewModel>($"api/MedicalNotes/{id}");
        }

        public async Task<MedicalNotesViewModel> CreateMedicalNotesAsync(MedicalNotesViewModel MedicalNotes)
        {
            return await _apiClient.PostAsync<MedicalNotesViewModel, MedicalNotesViewModel>("api/MedicalNotes", MedicalNotes);
        }

        public async Task<MedicalNotesViewModel> UpdateMedicalNotesAsync(int id, MedicalNotesViewModel MedicalNotes)
        {
            return await _apiClient.PutAsync<MedicalNotesViewModel, MedicalNotesViewModel>($"api/MedicalNotes/{id}", MedicalNotes);
        }

        public async Task DeleteMedicalNotesAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/MedicalNotes/{id}");
        }
    }
}
