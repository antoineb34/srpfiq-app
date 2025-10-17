using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourcesService _resourceService;

        public ResourcesController(IResourcesService resourceService)
        {
            _resourceService = resourceService;
        }

        // GET: api/Resources
        [HttpGet]
        public async Task<ActionResult<PaginatedResponse<ResourcesDTO>>> GetAll(
            [FromQuery] int start = 0,
            [FromQuery] int limit = 10,
            [FromQuery] string? service = null,
            [FromQuery] string? quartier = null,
            [FromQuery] string? bus = null)
        {
            PaginatedResponse<ResourcesDTO> resources;

            // 👉 Si filtres présents → GetFilteredAsync
            if (!string.IsNullOrWhiteSpace(service) || !string.IsNullOrWhiteSpace(quartier) || !string.IsNullOrWhiteSpace(bus))
            {
                resources = await _resourceService.GetFilteredAsync(service, quartier, bus, start, limit);
            }
            else
            {
                resources = await _resourceService.GetAllAsync(start, limit);
            }

            return Ok(resources);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ResourcesDTO>>> GetSearch(int start = 0, int limit = 10, [FromQuery] Dictionary<string, string[]> search = null)
        {
            var excludedKeys = new List<string> { "start", "limit", "__RequestVerificationToken" };

            if (search.ContainsKey("service") && string.IsNullOrWhiteSpace(search["service"][0]))
            {
                excludedKeys.Add("service");
            }

            if (search.ContainsKey("quartier") && string.IsNullOrWhiteSpace(search["quartier"][0]))
            {
                excludedKeys.Add("quartier");
            }

            if (search.ContainsKey("bus") && string.IsNullOrWhiteSpace(search["bus"][0]))
            {
                excludedKeys.Add("bus");
            }

            var filteredSearch = search?
            .Where(kvp => !excludedKeys.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            var result = await _resourceService.GetSearchAsync(start, limit, filteredSearch);
            return Ok(result);
        }

        // GET: api/Resources/5
        [Authorize(Roles = "5")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ResourcesDTO>> GetById(int id)
        {
            var resource = await _resourceService.GetByIdAsync(id);
            if (resource == null)
                return NotFound();

            return Ok(resource);
        }

        // POST: api/Resources
        [Authorize(Roles = "5")]
        [HttpPost]
        public async Task<ActionResult<ResourcesDTO>> Create([FromBody] ResourcesDTO resourceDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var createdResource = await _resourceService.CreateAsync(resourceDto);

                return CreatedAtAction(nameof(GetById), new { id = createdResource.ID }, createdResource);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Resources/5
        [Authorize(Roles = "5")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ResourcesDTO resourceDto)
        {
            if (id != resourceDto.ID)
                return BadRequest("ID mismatch");

            var existingResource = await _resourceService.GetByIdAsync(id);
            if (existingResource == null)
                return NotFound();

            var updated = await _resourceService.UpdateAsync(id, resourceDto);
            if (!updated) return BadRequest("Update failed");

            return NoContent();
        }

        // DELETE: api/Resources/5
        [Authorize(Roles = "5")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingResource = await _resourceService.GetByIdAsync(id);
            if (existingResource == null)
                return NotFound();

            var deleted = await _resourceService.DeleteAsync(id);
            if (!deleted) return BadRequest("Delete failed");

            return NoContent();
        }
    }
}

