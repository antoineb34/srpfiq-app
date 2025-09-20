using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_Infrastructure.Data;

namespace SRPFIQ_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCategoriesController : ControllerBase
    {
        private readonly SRPFIQContext _context;

        public ResourceCategoriesController(SRPFIQContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCategoriesDTO>>> GetAll()
        {
            var categories = await _context.ResourceCategories
                .Select(c => new ResourceCategoriesDTO
                {
                    ID = c.ID,
                    Name = c.Name,
                    Active = c.Active,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();

            return Ok(categories);
        }
    }
}
