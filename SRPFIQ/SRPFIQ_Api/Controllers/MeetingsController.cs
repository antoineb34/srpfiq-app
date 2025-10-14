using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateMeetingsDTO;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_ApplicationCore.DTO.UpdateMeetingsDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces.Meeting;
using SRPFIQ_MVC.Models.Meeting;
using System.Data;

namespace SPRFIQ_API.Controllers
{
    //[Authorize(Roles = "1,2,5")]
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

        // GET: api/Meetings/byRequest/5
        [HttpGet("byRequest/{idRequest}")]
        public async Task<ActionResult<IEnumerable<MeetingsDTO>>> GetAll(int idRequest, [FromQuery] List<string> roles)
        {
            var meetingsService = await _meetingsService.GetAllByIdRequestAsync(idRequest, roles);

            return Ok(meetingsService);
        }

        // GET: api/Meetings/byRequest/5/byRole/2
        [HttpGet("byRequest/{idRequest}/byRole/{role}")]
        public async Task<ActionResult<MeetingsStatsDTO>> GetAll(int idRequest, int role)
        {
            var stats = await _meetingsService.GetAllByIdRequestByRoleAsync(idRequest, role);

            return Ok(stats);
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
        public async Task<IActionResult> Create([FromBody] CreateMeetingsDTO meetingDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMeetings = await _meetingsService.CreateAsync(meetingDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdMeetings.ID }, createdMeetings);
        }

        // PUT: api/Meetings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateMeetingsDTO dto)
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

