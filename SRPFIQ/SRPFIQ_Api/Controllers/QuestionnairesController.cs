using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionnairesController : ControllerBase
    {
        private readonly IQuestionnaireService _questionnaireService;

        public QuestionnairesController(IQuestionnaireService questionnaireService)
        {
            _questionnaireService = questionnaireService;
        }

        // GET: api/<QuestionnairesController>
        [HttpGet]
        public async Task<ActionResult<List<QuestionnaireDTO>>> GetAll()
        {
            return Ok(await _questionnaireService.GetAllQuestionnaireDTOAsync());
        }

        [HttpGet("active")]
        public async Task<ActionResult<QuestionnaireDTO>> GetActive()
        {
            var questionnaire = await _questionnaireService.GetActiveQuestionnaireAsync();
            if (questionnaire == null) return NotFound();
            return Ok(questionnaire);
        }

        [HttpPut("activate/{id}")]
        public async Task<ActionResult> Activate(int id)
        {
            var result = await _questionnaireService.ActivateAsync(id);
            if (!result)
                return NotFound($"Aucun questionnaire trouvé avec l'ID {id}.");

            return Ok();
        }

        // POST api/<QuestionnairesController>
        [HttpPost]
        public async Task<ActionResult<QuestionnaireDTO>> Create(QuestionnaireDTO model)
        {
            var created = await _questionnaireService.CreateAsync(model);
            return CreatedAtAction(nameof(GetActive), new { id = created.ID }, created);
        }

        // DELETE api/<QuestionnairesController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _questionnaireService.DeleteAsync(id);
            return result ? Ok() : BadRequest("Ce questionnaire contient déjà des réponses.");
        }
    }
}
