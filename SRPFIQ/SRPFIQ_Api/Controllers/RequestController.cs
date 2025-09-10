using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SRPFIQ_ApplicationCore.DTO.CloseRequest;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using SRPFIQ_MVC.Models.Request;

namespace SRPFIQ_API.Controllers
{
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
        public async Task<ActionResult<IEnumerable<RequestDTO>>> GetAll(string mode, string sortBy, string sortDirection, string id, int start = 0, int limit = 10)
        {
            var result = await _requestService.GetAllAsync(mode, sortBy, sortDirection, id, start, limit);
            return Ok(result);
        }

        //api/Request
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<RequestDTO>>> GetSearch(string mode, string sortBy, string sortDirection, int start = 0, int limit = 10, [FromQuery] Dictionary<string, string> search = null)
        {
            var excludedKeys = new List<string> { "mode", "sortBy", "sortDirection", "start", "limit", "requestStatus", "__RequestVerificationToken" };
            if (search.ContainsKey("FolioNumber") && string.IsNullOrWhiteSpace(search["FolioNumber"]))
            {
                excludedKeys.Add("FolioNumber");
            }

            if (search.ContainsKey("LastName") && !string.IsNullOrWhiteSpace(search["LastName"]) && search.ContainsKey("FirstName") && !string.IsNullOrWhiteSpace(search["FirstName"]))
            {
                excludedKeys.Add("FirstName");
                search["LastName"] = search["FirstName"] + ' ' + search["LastName"];
            }
            else
            {
                if (search.ContainsKey("LastName") && string.IsNullOrWhiteSpace(search["LastName"]))
                {
                    excludedKeys.Add("LastName");
                }
                if (search.ContainsKey("FirstName") && string.IsNullOrWhiteSpace(search["FirstName"]))
                {
                    excludedKeys.Add("FirstName");
                }
            }
           
            if (search.ContainsKey("requestStatus") && string.IsNullOrWhiteSpace(search["requestStatus"]))
            {
                excludedKeys.Add("requestStatus");
            }
            if (search.ContainsKey("evalStatus") && string.IsNullOrWhiteSpace(search["evalStatus"]))
            {
                excludedKeys.Add("evalStatus");
            }
            if (search.ContainsKey("MaternalExperiences") && string.IsNullOrWhiteSpace(search["MaternalExperiences"]))
            {
                excludedKeys.Add("MaternalExperiences");
            }
            if (search.ContainsKey("user") && string.IsNullOrWhiteSpace(search["user"]))
            {
                excludedKeys.Add("user");
            }
            var filteredSearch = search?
            .Where(kvp => !excludedKeys.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            var result = await _requestService.GetSearchAsync(mode, sortBy, sortDirection, start, limit, filteredSearch);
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

        [HttpPost]
        public async Task<ActionResult<RequestDTO>> Create(RequestDTO dto)
        {
            var newRequest = await _requestService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newRequest.ID }, newRequest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RequestDTO dto)
        {
            var updated = await _requestService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpPut("Close/{id}")]
        public async Task<ActionResult> CloseRequest(int id, CloseRequestDTO dto)
        {
            var updated = await _requestService.CloseRequestAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _requestService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}

