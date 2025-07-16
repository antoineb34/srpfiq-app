using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionnaireQuestionsController : ControllerBase
    {
        private readonly IQuestionnaireQuestionService _service;

        public QuestionnaireQuestionsController(IQuestionnaireQuestionService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionnaireQuestionDTO>> Get(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("questionnaire/{questionnaireId}")]
        public async Task<ActionResult<List<QuestionnaireQuestionDTO>>> GetByQuestionnaireId(int questionnaireId)
        {
            return Ok(await _service.GetByQuestionnaireIdAsync(questionnaireId));
        }

        [HttpPost]
        public async Task<ActionResult<QuestionnaireQuestionDTO>> Create(QuestionnaireQuestionDTO dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.ID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuestionnaireQuestionDTO dto)
        {
            if (id != dto.ID) return BadRequest("ID mismatch.");
            var updated = await _service.UpdateAsync(dto);
            return updated ? Ok() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
