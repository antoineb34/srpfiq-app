using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.CreateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.UpdateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

namespace SRPFIQ_Api.Controllers
{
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

        // POST: QuestionnaireAnswerController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateQuestionnaireAnswersDTO questionnaireAnswerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdQuestionnaireAnswer = await _questionnaireAnswersService.CreateAsync(questionnaireAnswerDto);

            return CreatedAtAction(nameof(GetAll), new { id = createdQuestionnaireAnswer.ID }, createdQuestionnaireAnswer);
        }

        // POST: QuestionnaireAnswerController/Edit/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, UpdateQuestionnaireAnswersDTO questionnaireAnswer)
        {
            var existingMedicalNote = await _questionnaireAnswersService.GetByIdAsync(id);

            if (existingMedicalNote == null)
                return NotFound();

            await _questionnaireAnswersService.UpdateAsync(id, questionnaireAnswer);
            return NoContent();
        }

        // POST: QuestionnaireAnswerController/Delete/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var questionnaireAnswer = await _questionnaireAnswersService.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return NotFound();

            await _questionnaireAnswersService.DeleteAsync(id);
            return NoContent();
        }
    }
}
