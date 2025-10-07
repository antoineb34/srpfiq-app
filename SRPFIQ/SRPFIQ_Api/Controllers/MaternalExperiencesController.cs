using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.UpdateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "1,2,5")]
    [Route("api/[controller]")]
    [ApiController]
    public class MaternalExperiencesController : ControllerBase
    {
        private readonly IMaternalExperiencesService _maternalExperiencesService;

        public MaternalExperiencesController(IMaternalExperiencesService maternalExperiencesService)
        {
            _maternalExperiencesService = maternalExperiencesService ?? throw new ArgumentNullException(nameof(maternalExperiencesService));
        }

        // GET: MaternalExperiencesController
        [HttpGet("byRequest/{idRequest}")]
        public async Task<ActionResult>GetAll(int idRequest)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetAllByIdRequestAsync(idRequest);
            
            return Ok(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperiencesService == null) return NotFound();
            return Ok(maternalExperiencesService);
        }
        
        // POST: MaternalExperiencesController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateMaternalExperiencesDTO maternalExperienceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMaternalExperiences = await _maternalExperiencesService.CreateAsync(maternalExperienceDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdMaternalExperiences.ID }, createdMaternalExperiences);
        }

        // POST: MaternalExperiencesController/Edit/5
        [HttpPut("{id}")]
        public async Task<ActionResult<MaternalExperiencesDTO>> Edit(int id, UpdateMaternalExperiencesDTO maternalExperience)
        {

           var existingMaternalExperience= await _maternalExperiencesService.GetByIdAsync(id);

            if (existingMaternalExperience == null)
                return NotFound();

            await _maternalExperiencesService.UpdateAsync(id, maternalExperience);
            return NoContent();
        }

        // POST: MaternalExperiencesController/Delete/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var maternalExperience = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperience == null)
                return NotFound();

            await _maternalExperiencesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
