using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionDisplayController : ControllerBase
    {
        private readonly IQuestionDisplayService _questionDisplayService;

        public QuestionDisplayController(IQuestionDisplayService questionDisplayService)
        {
            _questionDisplayService = questionDisplayService;
        }

        /// <summary>
        /// Récupère les questions d'un questionnaire pour un utilisateur et une demande spécifiques
        /// </summary>
        [HttpGet("questionnaire/{questionnaireId}/request/{requestId}/user/{userId}")]
        public async Task<ActionResult<List<QuestionWithOptionsDTO>>> GetQuestionnaireForUserRequest(
            int questionnaireId, int requestId, int userId)
        {
            try
            {
                var questions = await _questionDisplayService.GetQuestionnaireForUserRequestAsync(
                    questionnaireId, requestId, userId);

                return Ok(questions);
            }
            catch (Exception ex)
            {
                // Log l'erreur
                return StatusCode(500, new { message = "Erreur lors de la récupération des questions", error = ex.Message });
            }
        }

        /// <summary>
        /// Sauvegarde les réponses du questionnaire
        /// </summary>
        [HttpPost("answers")]
        public async Task<ActionResult> SaveAnswers([FromBody] QuestionnaireAnswersSubmissionDTO submission)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _questionDisplayService.SaveAnswersAsync(submission);

                if (success)
                {
                    return Ok(new { message = "Réponses sauvegardées avec succès" });
                }
                else
                {
                    return StatusCode(500, new { message = "Erreur lors de la sauvegarde des réponses" });
                }
            }
            catch (Exception ex)
            {
                // Log l'erreur
                return StatusCode(500, new { message = "Erreur lors de la sauvegarde", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère le questionnaire actif
        /// </summary>
        //[HttpGet("active")]
        //public async Task<ActionResult<QuestionnaireDTO>> GetActiveQuestionnaire()
        //{
        //    try
        //    {
        //        var questionnaire = await _questionDisplayService.GetActiveQuestionnaireAsync();

        //        if (questionnaire == null)
        //        {
        //            return NotFound(new { message = "Aucun questionnaire actif trouvé" });
        //        }

        //        return Ok(questionnaire);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Erreur lors de la récupération du questionnaire actif", error = ex.Message });
        //    }
        //}

    }
}
