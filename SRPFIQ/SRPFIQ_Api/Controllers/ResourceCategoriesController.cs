using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCategories;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_Infrastructure.Data;
using SRPFIQ_Infrastructure.Repositories;

namespace SRPFIQ_API.Controllers
{
    //[Authorize(Roles ="5")]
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
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateResourceCategoriesDTO resourceCategoriesDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _repositoryCRUD.CreateAsync(resourceCategoriesDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdResource.ID }, createdResource);
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> Activate(int id)
        {
            var ok = await _repositoryCRUD.ActivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var ok = await _repositoryCRUD.DeactivateAsync(id);
            return ok ? NoContent() : NotFound();
        }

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
