using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCategories;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCategoriesController : ControllerBase
    {
        private readonly IResourceCategoriesService _repositoryCRUD;

        public ResourceCategoriesController(IResourceCategoriesService resourceCategories)
        {
            _repositoryCRUD = resourceCategories;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCategoriesDTO>>> GetAll()
        {
            var categories = await _repositoryCRUD.GetAllAsync();
            return Ok(categories);
        }

        // POST: api/Resources
        [Authorize(Roles = "5")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateResourceCategoriesDTO resourceCategoriesDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _repositoryCRUD.CreateAsync(resourceCategoriesDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdResource.ID }, createdResource);
        }

        [Authorize(Roles = "5")]
        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> Activate(int id)
        {
            var ok = await _repositoryCRUD.ActivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [Authorize(Roles = "5")]
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var ok = await _repositoryCRUD.DeactivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [Authorize(Roles = "5")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _repositoryCRUD.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
