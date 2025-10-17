using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_Infrastructure.Data;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCities;
using SRPFIQ_Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCitiesController : ControllerBase
    {
        private readonly IResourceCitiesService _repositoryCRUD;

        public ResourceCitiesController(IResourceCitiesService resourceCities)
        {
            _repositoryCRUD = resourceCities;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCitiesDTO>>> GetAll()
        {
            var cities = await _repositoryCRUD.GetAllAsync();
            return Ok(cities);
        }



        // POST: api/Resources
        [Authorize(Roles = "5")]
        [HttpPost]
        public async Task<ActionResult<CreateResourceCitiesDTO>> Create([FromBody] CreateResourceCitiesDTO resourceCitiesDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _repositoryCRUD.CreateAsync(resourceCitiesDto);

            return CreatedAtAction(nameof(Index), new { id = createdResource.ID }, createdResource);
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
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var deleted = await _repositoryCRUD.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}


