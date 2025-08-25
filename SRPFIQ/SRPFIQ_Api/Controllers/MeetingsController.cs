using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Entites;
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
        public async Task<ActionResult<IEnumerable<Meetings>>> GetAll()
        {
            var result = await _meetingsService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/Meetings/byRequest
        [HttpGet("byRequest/{idRequest}")]
        public async Task<ActionResult> GetAll(int idRequest)
        {
            var meetingsService = await _meetingsService.GetAllByIdRequestAsync(idRequest);

            return Ok(meetingsService);
        }

        // GET: api/Meetings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Meetings>> GetById(int id)
        {
            var meeting = await _meetingsService.GetByIdAsync(id);
            if (meeting == null)
                return NotFound();

            return Ok(meeting);
        }

        // POST: api/Meetings
        [HttpPost]
        public async Task<ActionResult<Meetings>> Create(Meetings dto)
        {
            // var created = await _meetingsService.CreateAsync(dto);
            // return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
            throw new NotImplementedException();
        }

        // PUT: api/Meetings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Meetings dto)
        {
            // if (id != dto.ID)
            //     return BadRequest("ID mismatch");

            // var success = await _meetingsService.UpdateAsync(id, dto);
            // if (!success)
            //     return NotFound();

            // return NoContent();
            throw new NotImplementedException();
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

