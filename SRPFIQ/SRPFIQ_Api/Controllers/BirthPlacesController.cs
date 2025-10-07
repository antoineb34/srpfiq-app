using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.BirthPlacesDTO;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "1,2,5")]
    [Route("api/[controller]")]
    [ApiController]
    public class BirthPlacesController : ControllerBase
    {
        private readonly IBirthPlacesService _birthPlacesService;

        public BirthPlacesController(IBirthPlacesService birthPlacesService)
        {
            _birthPlacesService = birthPlacesService ?? throw new ArgumentNullException(nameof(birthPlacesService));
        }

        // GET: BirthPlacesController
        [HttpGet]
        public async Task<ActionResult>GetAll()
        {
            var birthPlacesService = await _birthPlacesService.GetAllAsync();
            
            return Ok(birthPlacesService);
        }

        // GET: BirthPlacesController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var birthPlacesService = await _birthPlacesService.GetByIdAsync(id);
            if (birthPlacesService == null) return NotFound();
            return Ok(birthPlacesService);
        }

        // POST: BirthPlacesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(BirthPlacesDTO birthPlacesService)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdBirthPlacesService = await _birthPlacesService.CreateAsync(birthPlacesService);

            return CreatedAtAction(nameof(GetById), new { id = createdBirthPlacesService.ID }, createdBirthPlacesService);
        }

        // POST: BirthPlacesController/Edit/5
        [HttpPut("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, BirthPlacesDTO birthPlacesService)
        {

           var existingBirthPlaces= await _birthPlacesService.GetByIdAsync(id);

            if (existingBirthPlaces == null)
                return NotFound();

            await _birthPlacesService.UpdateAsync(id, birthPlacesService);
            return NoContent();
        }

        // POST: BirthPlacesController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var birthPlacesService = await _birthPlacesService.GetByIdAsync(id);
            if (birthPlacesService == null)
                return NotFound();

            await _birthPlacesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
