using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "1,2,5")]
    [Route("api/[controller]")]
    [ApiController]
    public class MaternalExperiencesThemesController : ControllerBase
    {
        private readonly IMaternalExperiencesThemesService _MaternalExperiencesThemesService;

        public MaternalExperiencesThemesController(IMaternalExperiencesThemesService MaternalExperiencesThemesService)
        {
            _MaternalExperiencesThemesService = MaternalExperiencesThemesService ?? throw new ArgumentNullException(nameof(MaternalExperiencesThemesService));
        }

        // GET: MaternalExperiencesThemesController
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var maternalExperiencesThemesService = await _MaternalExperiencesThemesService.GetAllAsync();

            return Ok(maternalExperiencesThemesService);
        }

        // GET: MaternalExperiencesThemesController/PreNatal
        [HttpGet("PreNatal")]
        public async Task<ActionResult> GetPreNatal()
        {
            var maternalExperiencesThemesService = await _MaternalExperiencesThemesService.GetAllAsync();
            var preNatalMaternalExperiencesThemesService = maternalExperiencesThemesService.Where(m => m.IsPrenatal).OrderBy(m => m.Name);

            return Ok(preNatalMaternalExperiencesThemesService);
        }

        // GET: MaternalExperiencesThemesController/PostNatal
        [HttpGet("PostNatal")]
        public async Task<ActionResult> GetPostNatal()
        {
            var maternalExperiencesThemesService = await _MaternalExperiencesThemesService.GetAllAsync();
            var postNatalMaternalExperiencesThemesService = maternalExperiencesThemesService.Where(m => !m.IsPrenatal).OrderBy(m => m.Name);

            return Ok(postNatalMaternalExperiencesThemesService);
        }

        // GET: MaternalExperiencesThemesController/PostNatal
        [HttpGet("ByRequest/{idRequest}/{isPrenatal}")]
        public async Task<ActionResult> GeByIdRequest(int idRequest, bool isPreNatal)
        {
            var maternalExperiencesThemesService = await _MaternalExperiencesThemesService.GetAllByIdRequestAsync(idRequest, isPreNatal);
            return Ok(maternalExperiencesThemesService);
        }

        // GET: MaternalExperiencesThemesController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var MaternalExperiencesThemesService = await _MaternalExperiencesThemesService.GetByIdAsync(id);
            if (MaternalExperiencesThemesService == null) return NotFound();
            return Ok(MaternalExperiencesThemesService);
        }

        // POST: MaternalExperiencesThemesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaternalExperiencesThemesDTO maternalExperience)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMaternalExperiencesThemes = await _MaternalExperiencesThemesService.CreateAsync(maternalExperience);

            return CreatedAtAction(nameof(GetById), new { id = createdMaternalExperiencesThemes.ID }, createdMaternalExperiencesThemes);
        }

        // POST: MaternalExperiencesThemesController/Edit/5
        [HttpPut("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult<MaternalExperiencesThemesDTO>> Edit(int id, MaternalExperiencesThemesDTO maternalExperience)
        {

           var existingMaternalExperience= await _MaternalExperiencesThemesService.GetByIdAsync(id);

            if (existingMaternalExperience == null)
                return NotFound();

            await _MaternalExperiencesThemesService.UpdateAsync(id, maternalExperience);
            return NoContent();
        }

        // POST: MaternalExperiencesThemesController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var maternalExperience = await _MaternalExperiencesThemesService.GetByIdAsync(id);
            if (maternalExperience == null)
                return NotFound();

            await _MaternalExperiencesThemesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
