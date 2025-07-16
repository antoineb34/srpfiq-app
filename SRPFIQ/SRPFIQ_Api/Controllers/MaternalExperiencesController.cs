using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_Api.Controllers
{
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
        [HttpGet]
        public async Task<ActionResult>GetAll()
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetAllAsync();
            
            return Ok(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Details/5
        [HttpGet("MaternalExperiences/details/{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperiencesService == null) return NotFound();
            return Ok(maternalExperiencesService);
        }

        // POST: MaternalExperiencesController/Create
        [HttpPost("MaternalExperiences/create")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaternalExperiencesDTO maternalExperience)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMaternalExperiences = await _maternalExperiencesService.CreateAsync(maternalExperience);

            return CreatedAtAction(nameof(GetById), new { id = createdMaternalExperiences.ID }, createdMaternalExperiences);
        }

        // POST: MaternalExperiencesController/Edit/5
        [HttpPut("MaternalExperiences/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MaternalExperiencesDTO maternalExperience)
        {

           var existingMaternalExperience= await _maternalExperiencesService.GetByIdAsync(id);

            if (existingMaternalExperience == null)
                return NotFound();

            await _maternalExperiencesService.UpdateAsync(id, maternalExperience);
            return NoContent();
        }

        // POST: MaternalExperiencesController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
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
