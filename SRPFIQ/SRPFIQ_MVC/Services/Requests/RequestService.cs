using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Services.Requests
{
    public class RequestService : IRequestService
    {
        private readonly IApiClientService _apiClient;

        public RequestService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(string mode, string sortBy, string sortDirection, int start = 0, int limit = 10)
        {
            var url = $"api/requests?mode={mode}&sortBy={sortBy}&sortDirection={sortDirection}&start={start}&limit={limit}";

            var result = await _apiClient.GetAsync<PaginatedViewModel<RequestViewModel>>(url);

            if (result == null)
            {
                return new PaginatedViewModel<RequestViewModel>
                {
                    Items = Array.Empty<RequestViewModel>(),
                    Start = start,
                    Limit = limit,
                    TotalCount = 0
                };
            }

            return result;
        }

        public async Task<RequestViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<RequestViewModel>($"api/requests/{id}");
        }

        public async Task<RequestViewModel> CreateAsync(RequestViewModel request)
        {
            return await _apiClient.PostAsync<RequestViewModel, RequestViewModel>("api/requests", request);
        }

        public async Task<RequestViewModel> UpdateAsync(int id, RequestViewModel request)
        {
            return await _apiClient.PutAsync<RequestViewModel, RequestViewModel>($"api/requests/{id}", request);
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/requests/{id}");
        }

        
    }
}


