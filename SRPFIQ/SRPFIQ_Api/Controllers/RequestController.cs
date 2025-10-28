using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.ChangeStatusRequest;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Interfaces.Requests;

namespace SRPFIQ_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        //api/Request
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RequestDTO>>> GetAll(string requestStatus, string sortBy, string sortDirection, string id, [FromQuery] List<string> roles, int start = 0, int limit = 10)
        {
            var result = await _requestService.GetAllAsync(requestStatus, sortBy, sortDirection, id, roles, start, limit);
            return Ok(result);
        }

        //api/Request
        [Authorize(Roles="5")]
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<RequestDTO>>> GetSearch(string sortBy, string sortDirection, int start = 0, int limit = 10, [FromQuery] Dictionary<string, string[]> search = null)
        {
            //Mise en variable « excludedKeyx » des clefs à sortir des filtres de le recherche
            var excludedKeys = new List<string> { "sortBy", "sortDirection", "start", "limit", "__RequestVerificationToken" };

            if (search.ContainsKey("FolioNumber") && string.IsNullOrWhiteSpace(search["FolioNumber"][0]))
            {
                excludedKeys.Add("FolioNumber");
            }

            if (search.ContainsKey("LastName") && !string.IsNullOrWhiteSpace(search["LastName"][0]) && search.ContainsKey("FirstName") && !string.IsNullOrWhiteSpace(search["FirstName"][0]))
            {
                excludedKeys.Add("FirstName");
                search["LastName"][0] = search["FirstName"][0].Trim() + ' ' + search["LastName"][0].Trim();
            }
            else
            {
                if (search.ContainsKey("LastName") && string.IsNullOrWhiteSpace(search["LastName"][0]))
                {
                    excludedKeys.Add("LastName");
                }
                if (search.ContainsKey("FirstName") && string.IsNullOrWhiteSpace(search["FirstName"][0]))
                {
                    excludedKeys.Add("FirstName");
                }
            }

            if (search.ContainsKey("evalStatus") && (string.IsNullOrWhiteSpace(search["evalStatus"][0]) || search["evalStatus"].Length == 3))
            {
                excludedKeys.Add("evalStatus");
            }
            if (search.ContainsKey("MaternalExperiences") && (string.IsNullOrWhiteSpace(search["MaternalExperiences"][0]) || search["MaternalExperiences"].Length == 3))
            {
                excludedKeys.Add("MaternalExperiences");
            }
            if (search.ContainsKey("UserId") && string.IsNullOrWhiteSpace(search["UserId"][0]))
            {
                excludedKeys.Add("UserId");
            }

            //Retrait des clefs à retirer de la recherche.
            var filteredSearch = search?
            .Where(kvp => !excludedKeys.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            //Appel à la recherche
            var result = await _requestService.GetSearchAsync(sortBy, sortDirection, start, limit, filteredSearch);
            return Ok(result);
        }

        //api/Request/id
        [HttpGet("{id}")]
        public async Task<ActionResult<RequestDTO>> GetById(int id)
        {
            var request = await _requestService.GetByIdAsync(id);
            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [Authorize(Roles = "1,5")]
        [HttpPut("ChangeStatusRequest/{id}")]
        public async Task<ActionResult> ChangeStatusRequest(int id, ChangeStatusRequestDTO dto)
        {
            var updated = await _requestService.ChangeStatusRequestAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpGet("assigned/{idUser}/{requestId}")]
        public async Task<ActionResult<bool>> IsRequestAssignedToUser(int idUser, int requestId)
        {
            var exists = await _requestService.IsRequestAssignedToUser(requestId, idUser);

            return Ok(exists);
        }
    }
}