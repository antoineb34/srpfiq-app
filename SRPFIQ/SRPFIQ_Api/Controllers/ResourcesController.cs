using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;

namespace SRPFIQ_Api.Controllers
{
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
        public async Task<ActionResult<PaginatedResponse<ResourcesDTO>>> GetAll([FromQuery] int start = 0, [FromQuery] int limit = 10)
        {
            var resources = await _resourceService.GetAllAsync(start, limit);
            return Ok(resources);
        }

        // GET: api/Resources/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResourcesDTO>> GetById(int id)
        {
            var resource = await _resourceService.GetByIdAsync(id);
            if (resource == null)
                return NotFound();

            return Ok(resource);
        }

        // POST: api/Resources
        [HttpPost]
        public async Task<ActionResult<ResourcesDTO>> Create([FromBody] ResourcesDTO resourceDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _resourceService.CreateAsync(resourceDto);

            return CreatedAtAction(nameof(GetById), new { id = createdResource.ID }, createdResource);
        }

        // PUT: api/Resources/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ResourcesDTO resourceDto)
        {
            if (id != resourceDto.ID)
                return BadRequest("ID mismatch");

            var existingResource = await _resourceService.GetByIdAsync(id);
            if (existingResource == null)
                return NotFound();

            await _resourceService.UpdateAsync(id, resourceDto);

            return NoContent();
        }

        // DELETE: api/Resources/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingResource = await _resourceService.GetByIdAsync(id);
            if (existingResource == null)
                return NotFound();

            await _resourceService.DeleteAsync(id);

            return NoContent();
        }
    }
}
