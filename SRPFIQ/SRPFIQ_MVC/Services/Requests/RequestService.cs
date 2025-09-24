using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using SRPFIQ_ApplicationCore.DTO.Requests;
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

        public async Task<PaginatedViewModel<RequestViewModel>> GetAllAsync(string requestStatus, string sortBy, string sortDirection, string id, List<string> listeRoles, int start = 0, int limit = 10)
        {
            var roles = string.Join(",", listeRoles);
            var url = $"api/requests?requestStatus={requestStatus}&sortBy={sortBy}&sortDirection={sortDirection}&id={id}&roles={roles}&start={start}&limit={limit}";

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
        public async Task<PaginatedViewModel<RequestViewModel>> GetSearchAsync(IFormCollection search, string sortBy, string sortDirection, int start = 0, int limit = 10)
        {
            var folioNumber = search["FolioNumber"];
            var lastName = search["LastName"];
            var firstName = search["FirstName"];
            var evalStatus = search["evalStatus"];
            var requestStatus = search["requestStatus"];
            var maternalExperiences = search["MaternalExperiences"];
            var userId = search["UserId"];

            // Ajouter dynamiquement les filtres du formulaire

            _httpContextAccessor.HttpContext.Session.SetString("FolioNumber", folioNumber);

            _httpContextAccessor.HttpContext.Session.SetString("LastName", lastName);

            _httpContextAccessor.HttpContext.Session.SetString("FirstName", firstName);

            _httpContextAccessor.HttpContext.Session.SetString("evalStatus", string.Join(",", evalStatus));

            _httpContextAccessor.HttpContext.Session.SetString("UserId", userId);

            _httpContextAccessor.HttpContext.Session.SetString("MaternalExperiences", string.Join(",", maternalExperiences));

            var qb = new QueryBuilder
            {
                { "sortBy", sortBy },
                { "sortDirection", sortDirection },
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

            var url = "api/requests/search" + qb.ToQueryString();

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

        public async Task<RequestViewModel> ChangeStatusRequestAsync(int id, RequestViewModel request)
        {
            return await _apiClient.PutAsync<RequestViewModel, RequestViewModel>($"api/requests/ChangeStatusRequest/{id}", request);
        }

        public void ResetSearch()
        {
            _httpContextAccessor.HttpContext.Session.Remove("requestStatus");

            _httpContextAccessor.HttpContext.Session.Remove("FolioNumber");

            _httpContextAccessor.HttpContext.Session.Remove("LastName");

            _httpContextAccessor.HttpContext.Session.Remove("FirstName");

            _httpContextAccessor.HttpContext.Session.Remove("evalStatus");

            _httpContextAccessor.HttpContext.Session.Remove("UserId");

            _httpContextAccessor.HttpContext.Session.Remove("MaternalExperiences");

        }
    }
}


