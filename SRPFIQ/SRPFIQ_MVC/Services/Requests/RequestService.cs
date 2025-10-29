using Microsoft.AspNetCore.Http.Extensions;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Pagination;
using SRPFIQ_MVC.Models.Request;
using System.Security.Claims;

namespace SRPFIQ_MVC.Services.Requests
{
    public class RequestService : IRequestService
    {
        private readonly IUserService _userService;
        private readonly IApiClientService _apiClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestService(IApiClientService apiClient, IHttpContextAccessor httpContextAccessor, IUserService userService)
        {
            _apiClient = apiClient;
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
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
            _httpContextAccessor.HttpContext!.Session.SetString("FolioNumber", folioNumber!);
            _httpContextAccessor.HttpContext.Session.SetString("LastName", lastName!);
            _httpContextAccessor.HttpContext.Session.SetString("FirstName", firstName!);
            _httpContextAccessor.HttpContext.Session.SetString("EvalStatus", string.Join(",", evalStatus));
            _httpContextAccessor.HttpContext.Session.SetString("UserId", userId!);
            _httpContextAccessor.HttpContext.Session.SetString("RequestStatus", requestStatus!);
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
                    qb.Add(kvp.Key, val!);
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

        public async Task<bool> IsRequestAssignedToUser(int requestId, int idUser)
        {
            return await _apiClient.GetAsync<bool>($"api/requests/assigned/{idUser}/{requestId}");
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
            //Supprime les éléments de recherche en session
            _httpContextAccessor.HttpContext.Session.Remove("RequestStatus");
            _httpContextAccessor.HttpContext.Session.Remove("FolioNumber");
            _httpContextAccessor.HttpContext.Session.Remove("LastName");
            _httpContextAccessor.HttpContext.Session.Remove("FirstName");
            _httpContextAccessor.HttpContext.Session.Remove("EvalStatus");
            _httpContextAccessor.HttpContext.Session.Remove("UserId");
            _httpContextAccessor.HttpContext.Session.Remove("MaternalExperiences");

        }

        public async Task<AccessCheckCode> RequestAccessManagement(IRequestService requestService, int idRequest, ClaimsPrincipal user, string action, int? idRedacteur = null)
        {
            //Récupère les rôles de l'utilisateur connecté
            var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            var request = await requestService.GetByIdAsync(idRequest);

            // Vérifie si le dossier estclôturé depuis plus de 3 mois
            if (request.ClosedDate < DateTime.Now.AddMonths(-3))
            {
                return AccessCheckCode.NotFound;
            }
            
            // Vérifie l'autorisation d'accès
            if (!roles.Contains("5"))
            {
                // Vérifie si l'utilisateur est assigné au dossier
                var idUser = Int32.Parse(user.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                bool isAssigned = await requestService.IsRequestAssignedToUser(request.ID, idUser);
                bool isAuthorized = true;

                if ((action == "edit" || action == "details") && idRedacteur!=null)
                {
                    //Vérifie si le rédacteur a au moins un rôle en commun avec l'utilisateur connecté
                    var redacteurNoteRoles = (await _userService.GetById((int)idRedacteur)).UserRoles.Select(r => r.Id).ToList();
                    isAuthorized = redacteurNoteRoles.Any(r => roles.Contains(r.ToString()));
                }
                else if (action == "create" && request.ClosedDate!=null)
                {
                    isAuthorized = false;
                }

                // Refusé l'accès si une des deux conditions n'est pas remplie
                if (!isAssigned || !isAuthorized)
                {
                    return AccessCheckCode.AccessDenied;
                }

                //Renvoie sur la page d'édition si le dossier est en cours.
                if (action == "details" && request.ClosedDate == null)
                    return AccessCheckCode.RedirectAction;
                else if (action == "edit" && request.ClosedDate != null)
                    return AccessCheckCode.RedirectAction;
            }
            if (roles.Contains("5") && action == "details")
            {
                return AccessCheckCode.RedirectAction;
            }
            
            return AccessCheckCode.Ok;
        }
        public enum AccessCheckCode
        {
            Ok = 0,
            NotFound = 1,
            AccessDenied = 2,
            RedirectAction = 3,
        }
    }
}


