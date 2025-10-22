using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.CreateRequestNote;
using SRPFIQ_ApplicationCore.DTO.RequestNote;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.UpdateRequestNote;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Security.Claims;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RequestNotesController : ControllerBase
    {
        private readonly IRequestNoteService _requestNoteService;
        private readonly IRequestService _requestService;
        private readonly IUserService _userService;

        public RequestNotesController(IRequestNoteService requestNoteService, IRequestService requestService, IUserService userService)
        {
            _requestNoteService = requestNoteService;
            _requestService = requestService;
            _userService = userService;
        }

        [HttpGet("byRequest/{idRequest}")]
        public async Task<ActionResult<PaginatedResponse<RequestNoteDTO>>> GetAll(int idRequest, [FromQuery] string roles, [FromQuery] int start = 0, [FromQuery] int limit = 10)
        {
            var roleList = roles.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .ToList();
            var result = await _requestNoteService.GetAllAsync(idRequest, roleList, start, limit);
            return Ok(result);
        }

        [HttpGet("Count/{idRequest}")]
        public async Task<int> GetCount(int idRequest, [FromQuery] string roles)
        {
            var roleList = roles.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .ToList();
            var result = await _requestNoteService.GetCountAsync(idRequest, roleList);
            return result;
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
        public async Task<ActionResult<RequestNoteDTO>> Create(CreateRequestNoteDTO dto)
        {
            var newNote = await _requestNoteService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newNote.ID }, newNote);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRequestNoteDTO dto)
        {
            if (id != dto.ID)
                return BadRequest("ID mismatch");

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