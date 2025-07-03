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
        public async Task<ActionResult<List<Questionnaires>>> GetAll()
        {
            return Ok(await _questionnaireService.GetAllQuestionnaireDTOAsync());
        }

        [HttpGet("active")]
        public async Task<ActionResult<Questionnaires>> GetActive()
        {
            var questionnaire = await _questionnaireService.GetActiveQuestionnaireAsync();
            if (questionnaire == null) return NotFound();
            return Ok(questionnaire);
        }

        [HttpPut("activate/{id}")]
        public async Task<ActionResult> Activate(int id)
        {
            var success = await _questionnaireService.ActivateAsync(id);
            return success ? Ok() : NotFound();
        }

        // POST api/<QuestionnairesController>
        [HttpPost]
        public async Task<ActionResult<QuestionnaireDTO>> Create(QuestionnaireDTO model)
        {
            return Ok(await _questionnaireService.CreateAsync(model));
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
