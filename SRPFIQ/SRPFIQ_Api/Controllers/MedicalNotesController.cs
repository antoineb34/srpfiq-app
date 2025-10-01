using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MedicalNotes;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesCreate;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesUpdate;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "2,5")]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalNotesController : ControllerBase
    {
        private readonly IMedicalNotesService _medicalNotesService;
        public MedicalNotesController(IMedicalNotesService MedicalNotesService)
        {
            _medicalNotesService = MedicalNotesService ?? throw new ArgumentNullException(nameof(MedicalNotesService));
        }

        // GET: MedicalNotesController
        [HttpGet("byRequest/{idRequest}")]
        public async Task<ActionResult>GetAll(int idRequest)
        {
            var MedicalNotesService = await _medicalNotesService.GetAllByIdRequestAsync(idRequest);
            return Ok(MedicalNotesService);
        }

        // GET: MedicalNotesController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> getById(int id)
        {
            var MedicalNotesService = await _medicalNotesService.GetByIdAsync(id);
            if (MedicalNotesService == null) return NotFound();
            return Ok(MedicalNotesService);
        }

        // POST: MedicalNotesController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateMedicalNotesDTO medicalNoteDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMedicalNotes = await _medicalNotesService.CreateAsync(medicalNoteDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdMedicalNotes.ID }, createdMedicalNotes);
        }

        // POST: MedicalNotesController/Edit/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, UpdateMedicalNotesDTO medicalNote)
        {
            var existingMedicalNote = await _medicalNotesService.GetByIdAsync(id);

            if (existingMedicalNote == null)
                return NotFound();

            await _medicalNotesService.UpdateAsync(id, medicalNote);
            return NoContent();
        }

        // POST: MedicalNotesController/Delete/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var medicalNote = await _medicalNotesService.GetByIdAsync(id);
            if (medicalNote == null)
                return NotFound();

            await _medicalNotesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
