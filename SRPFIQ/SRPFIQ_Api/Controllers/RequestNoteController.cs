using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Interfaces.Requests;

namespace SRPFIQ_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestNotesController : ControllerBase
    {
        private readonly IRequestNoteService _requestNoteService;

        public RequestNotesController(IRequestNoteService requestNoteService)
        {
            _requestNoteService = requestNoteService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RequestNoteDTO>>> GetAll()
        {
            var result = await _requestNoteService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RequestNoteDTO>> GetById(int id)
        {
            var note = await _requestNoteService.GetByIdAsync(id);
            if (note == null)
                return NotFound();

            return Ok(note);
        }

        [HttpPost]
        public async Task<ActionResult<RequestNoteDTO>> Create(RequestNoteDTO dto)
        {
            var newNote = await _requestNoteService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newNote.ID }, newNote);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RequestNoteDTO dto)
        {
            var updated = await _requestNoteService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _requestNoteService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}

