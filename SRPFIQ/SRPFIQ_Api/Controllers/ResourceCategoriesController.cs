using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_Infrastructure.Data;

namespace SRPFIQ_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCategoriesController : ControllerBase
    {
        private readonly IResourceCategoriesService _resourceCategoriesService;

        public ResourceCategoriesController(IResourceCategoriesService resourceCategories)
        {
            _resourceCategoriesService = resourceCategories;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCategoriesDTO>>> GetAll()
        {
            var categories = await _resourceCategoriesService.GetAllAsync();
            return Ok(categories);
        }

        // POST: api/Resources
        [HttpPost]
        public async Task<ActionResult<ResourceCategoriesDTO>> Create([FromBody] ResourceCategoriesDTO resourceCategoriesDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResource = await _resourceCategoriesService.CreateAsync(resourceCategoriesDto);

            return CreatedAtAction(nameof(Index), new { id = createdResource.ID }, createdResource);
        }
    }
}
