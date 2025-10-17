using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionnaireAnswerController : ControllerBase
    {
        private readonly IQuestionnaireAnswerService _questionnaireAnswersService;
        public QuestionnaireAnswerController(IQuestionnaireAnswerService QuestionnaireAnswerService)
        {
            _questionnaireAnswersService = QuestionnaireAnswerService ?? throw new ArgumentNullException(nameof(QuestionnaireAnswerService));
        }

        // GET: QuestionnaireAnswerController
        [HttpGet("ByRequest/{idRequest}")]
        [Authorize(Roles = "1,5")]
        public async Task<ActionResult>GetAll(int idRequest)
        {
            var QuestionnaireAnswerService = await _questionnaireAnswersService.GetByIdRequestAsync(idRequest);
            return Ok(QuestionnaireAnswerService);
        }

        // GET: QuestionnaireAnswerController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> getById(int id)
        {
            var QuestionnaireAnswerService = await _questionnaireAnswersService.GetByIdAsync(id);
            if (QuestionnaireAnswerService == null) return NotFound();
            return Ok(QuestionnaireAnswerService);
        }

        // POST: QuestionnaireAnswerController/Delete/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "5")]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var questionnaireAnswer = await _questionnaireAnswersService.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return NotFound();

            await _questionnaireAnswersService.DeleteAsync(id);
            return NoContent();
        }
        [Authorize(Roles = "5")]
        [HttpDelete("Result/{id}")]
        public async Task<ActionResult> DeleteAnswerResult(int id)
        {
            await _questionnaireAnswersService.DeleteAnswerResultAsync(id);
            return NoContent();
        }

        [HttpPost("getOrCreate")]
        [Authorize(Roles = "1,5")]
        public async Task<IActionResult> GetOrCreate([FromBody] StartQuestionnaireDTO dto)
        {
            if (dto == null)
                return BadRequest("Requête invalide.");

            var answerId = await _questionnaireAnswersService
            .GetOrCreateQuestionnaireAnswerAsync(dto.IdQuestionnaire, dto.IdRequest, dto.IdUser);

            return Ok(new { QuestionnaireAnswerId = answerId });
        }

        /// <summary>
        /// Sauvegarder les réponses d'une page
        /// </summary>
        [Authorize(Roles = "1,5")]
        [HttpPost("save-page/{questionnaireAnswerId}")]
        public async Task<IActionResult> SavePage(int questionnaireAnswerId, [FromBody] List<UserReponseDTO> responses)
        {
            await _questionnaireAnswersService.SavePageAsync(questionnaireAnswerId, responses);
            return Ok(new { Message = "Réponses sauvegardées." });
        }

        /// <summary>
        /// Soumettre le questionnaire (le marquer comme terminé)
        /// </summary>
        [Authorize(Roles = "1,5")]
        [HttpPost("submit/{questionnaireAnswerId}")]
        public async Task<IActionResult> Submit(int questionnaireAnswerId)
        {
            await _questionnaireAnswersService.SubmitAsync(questionnaireAnswerId);
            return Ok(new { Message = "Questionnaire soumis avec succès." });
        }

        [HttpGet("by-request/{requestId}/questionnaire/{questionnaireId}")]
        public async Task<IActionResult> GetByRequestAndQuestionnaire(int requestId, int questionnaireId)
        {
            var result = await _questionnaireAnswersService.GetByRequestAndQuestionnaireAsync(requestId, questionnaireId);

            if (result == null)
                return NotFound(new { message = "Aucune réponse trouvée pour cette demande/questionnaire." });

            return Ok(result);
        }

        // GET: api/QuestionnaireAnswer/get-with-results/5
        [Authorize(Roles = "1,5")]
        [HttpGet("get-with-results/{questionnaireAnswerId}")]
        public async Task<IActionResult> GetWithResults(int questionnaireAnswerId)
        {
            var result = await _questionnaireAnswersService.GetWithResultsAsync(questionnaireAnswerId);
            if (result == null) return NotFound();

            return Ok(result);
        }
        [Authorize(Roles = "1,5")]
        [HttpPut("Result/{id}")]
        public async Task<IActionResult> UpdateCompositeResult(int id, [FromBody] CompositeAnswerDTO dto)
        {
            var existing = await _questionnaireAnswersService.GetByIdResultAsync(id);
            if (existing == null)
                return NotFound();

            // Reconstruire la valeur
            existing.Value = $"{dto.Value}|Nommé:{dto.Nomme}|Comblé:{dto.Comble}";
            await _questionnaireAnswersService.UpdateCompositeAnswersAsync(existing);

            return NoContent();
        }

    }
}
