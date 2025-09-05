using Microsoft.AspNetCore.WebUtilities;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_MVC.Services.Requests
{
    public class RequestService : IRequestService
    {
        private readonly IApiClientService _apiClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestService(IApiClientService apiClient, IHttpContextAccessor httpContextAccessor)
        {
            _apiClient = apiClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(IFormCollection search, string mode, string sortBy, string sortDirection, int start = 0, int limit = 10)
        {
            if (search.Count()>0)
            {
                var lastName = search["lastName"];
                var firstName = search["firstName"];
                var evalStatus = search["evalStatus"];
                var requestStatus = search["requestStatus"];
                var maternalExperiences = search["maternalExperiences"];
                var userId = search["volunteerId"];

                // Ajouter dynamiquement les filtres du formulaire
                if (!string.IsNullOrWhiteSpace(search["lastName"]))
                    _httpContextAccessor.HttpContext.Session.SetString("lastName", lastName);

                if (!string.IsNullOrWhiteSpace(search["firstName"]))
                    _httpContextAccessor.HttpContext.Session.SetString("firstName", firstName);

                if (!string.IsNullOrEmpty(search["evalStatus"]))
                    _httpContextAccessor.HttpContext.Session.SetString("evalStatus", evalStatus);

                if (!string.IsNullOrEmpty(search["user"]))
                    _httpContextAccessor.HttpContext.Session.SetString("user", userId);

                if (!string.IsNullOrEmpty(search["requestStatus"]))
                    _httpContextAccessor.HttpContext.Session.SetString("requestStatus", requestStatus);

                if (!string.IsNullOrEmpty(search["maternalExperience"]))
                    _httpContextAccessor.HttpContext.Session.SetString("maternalExperience", maternalExperiences);

            }
            

            var queryParams = search?
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            var url = $"api/requests?mode={mode}&sortBy={sortBy}&sortDirection={sortDirection}&start={start}&limit={limit}";
            
            url = QueryHelpers.AddQueryString(url, queryParams);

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


