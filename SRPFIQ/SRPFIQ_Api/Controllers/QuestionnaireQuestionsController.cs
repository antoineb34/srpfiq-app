using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    [Authorize(Roles = "1,5")]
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
        public async Task<ActionResult<QuestionsDTO>> Get(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("questionnaire/{questionnaireId}")]
        public async Task<ActionResult<List<QuestionsDTO>>> GetByQuestionnaireIdAsync(int questionnaireId)
        {
            return Ok(await _service.GetQuestionsByQuestionnaireIdAsync(questionnaireId));
        }
        [HttpPost("{id}/monter")]
        public async Task<ActionResult> Monter(int id)
        {
            var result = await _service.MoveUpAsync(id);
            return result ? Ok(true) : BadRequest("Impossible de monter la question.");
        }

        [HttpPost("{id}/descendre")]
        public async Task<ActionResult> Descendre(int id)
        {
            var result = await _service.MoveDownAsync(id);
            return result ? Ok(true) : BadRequest("Impossible de descendre la question.");
        }

        [HttpPost]
        public async Task<ActionResult<QuestionsDTO>> Create(QuestionsDTO dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.ID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuestionsDTO dto)
        {
            if (id != dto.ID) return BadRequest("ID mismatch.");
            var updated = await _service.UpdateAsync(dto);
            return updated ? Ok() : NotFound();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result ? Ok() : BadRequest("Ce questionnaire contient déjà des réponses.");
        }
        [HttpGet("GetActiveDataSources")]
        public async Task<ActionResult<IEnumerable<QuestionnaireDataSourceDTO>>> GetActiveDataSources()
        {
            var sources = await _service.GetActiveDataSourcesAsync();
            return Ok(sources);
        }
        [HttpPatch("{id}/desactiver")]
        public async Task<IActionResult> Desactiver(int id)
        {
            var result = await _service.DesactiverQuestionAsync(id);
            if (!result)
                return NotFound("Source de données introuvable");

            return Ok();
        }
        [HttpPatch("{id}/activer")]
        public async Task<IActionResult> Activer(int id)
        {
            var result = await _service.ActiverQuestionAsync(id);
            if (!result)
                return NotFound("Source de données introuvable");

            return Ok();
        }
    }
}
