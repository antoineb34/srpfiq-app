using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<IEnumerable<RequestDTO>>> GetAll(string mode, string sortBy, string sortDirection, int start = 0, int limit = 10, [FromQuery] Dictionary<string, string> search = null)
        {
            var excludedKeys = new[] { "mode", "sortBy", "sortDirection", "start", "limit" };

            var filteredSearch = search?
                .Where(kvp => !excludedKeys.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            var result = await _requestService.GetAllAsync(mode, sortBy, sortDirection, start, limit, filteredSearch);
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _requestService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}

