using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_Infrastructure.Data;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceCitiesController : ControllerBase
    {
        private readonly SRPFIQContext _context;

        public ResourceCitiesController(SRPFIQContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceCitiesDTO>>> GetAll()
        {
            var cities = await _context.ResourceCities
                .Select(c => new ResourceCitiesDTO
                {
                    ID = c.ID,
                    Name = c.Name,
                    Active = c.Active,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();

            return Ok(cities);
        }
    }
}


