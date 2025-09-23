using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_Infrastructure.Data;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCitiesController : ControllerBase
    {
        private readonly IResourceCitiesService _resourceCitiesService;

        public ResourceCitiesController(IResourceCitiesService resourceCities)
        {
            _resourceCitiesService = resourceCities;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCitiesDTO>>> GetAll()
        {
            var cities = await _resourceCitiesService.GetAllAsync();
            return Ok(cities);
        }

        // POST: api/Resources
        [HttpPost]
        public async Task<ActionResult<ResourceCitiesDTO>> Create([FromBody] ResourceCitiesDTO resourceCitiesDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _resourceCitiesService.CreateAsync(resourceCitiesDto);

            return CreatedAtAction(nameof(Index), new { id = createdResource.ID }, createdResource);
        }
    }
}


