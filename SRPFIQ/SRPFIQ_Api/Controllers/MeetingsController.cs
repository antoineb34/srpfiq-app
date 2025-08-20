using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Meeting;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Meeting;

namespace SPRFIQ_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingsController : ControllerBase
    {
        private readonly IMeetingsService _meetingsService;

        public MeetingsController(IMeetingsService meetingsService)
        {
            _meetingsService = meetingsService;
        }

        // GET: api/Meetings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeetingsDTO>>> GetAll()
        {
            var result = await _meetingsService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/Meetings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingsDTO>> GetById(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return Ok(meeting);
        }

        // POST: api/Meetings
        [HttpPost]
        public async Task<ActionResult<MeetingsDTO>> Create(MeetingsDTO dto)
        {
            var created = await _meetingsService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
        }

        // PUT: api/Meetings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MeetingsDTO dto)
        {
            if (id != dto.ID)
                return BadRequest("ID mismatch");

            var success = await _meetingsService.UpdateAsync(id, dto);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/Meetings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _meetingsService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}

