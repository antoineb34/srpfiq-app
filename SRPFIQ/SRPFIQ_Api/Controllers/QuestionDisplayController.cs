using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "5")]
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
    }
}
