using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Requests;

namespace SRPFIQ_MVC.Services.Requests
{
    public class RequestNoteService : IRequestNoteService
    {
        private readonly IApiClientService _apiClient;

        public RequestNoteService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<PaginatedViewModel<RequestNoteViewModel>> GetAllAsync(int idRequest, List<string> listeRoles, int start = 0, int limit = 10)
        {
            var roles = string.Join(",", listeRoles);
            var url = $"api/requestNotes/byRequest/{idRequest}?roles={roles}&start={start}&limit={limit}";

            var result = await _apiClient.GetAsync<PaginatedViewModel<RequestNoteViewModel>>(url);

            if (result == null)
            {
                return new PaginatedViewModel<RequestNoteViewModel>
                {
                    Items = Array.Empty<RequestNoteViewModel>(),
                    Start = start,
                    Limit = limit,
                    TotalCount = 0
                };
            }

            return result;
        }

        public async Task<int> GetNotesCountAsync(int idRequest, List<string> listeRoles)
        {
            var roles = string.Join(",", listeRoles);
            var url = $"api/requestNotes/Count/{idRequest}?roles={roles}";

            var result = await _apiClient.GetAsync<int>(url);

            return result;
        }

        public async Task<RequestNoteViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<RequestNoteViewModel>($"api/requestNotes/{id}");
        }

        public async Task<RequestNoteViewModel> CreateAsync(RequestNoteViewModel note)
        {
            return await _apiClient.PostAsync<RequestNoteViewModel, RequestNoteViewModel>("api/requestNotes", note);
        }

        public async Task<RequestNoteViewModel> UpdateAsync(int id, RequestNoteViewModel note)
        {
            return await _apiClient.PutAsync<RequestNoteViewModel, RequestNoteViewModel>($"api/requestNotes/{id}", note);
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/requestNotes/{id}");
        }
    }
}


