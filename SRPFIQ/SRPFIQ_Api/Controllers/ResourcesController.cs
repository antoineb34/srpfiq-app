using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourcesService _resourcesService;

        public ResourcesController(IResourcesService resourcesService)
        {
            _resourcesService = resourcesService;
        }

        // GET: api/Resources
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var resources = await _resourcesService.GetAllAsync();
            return Ok(resources);
        }

        // GET: api/Resources/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null)
                return NotFound();

            return Ok(resource);
        }

        // POST: api/Resources
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ResourcesDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _resourcesService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
        }

        // PUT: api/Resources/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ResourcesDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _resourcesService.UpdateAsync(id, dto);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/Resources/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _resourcesService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
