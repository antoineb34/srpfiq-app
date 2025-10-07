using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SRPFIQ_Api.Controllers
{
    //[Authorize(Roles = "5")]
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionnaireDataSourceController : ControllerBase
    {
        private readonly IQuestionnaireDataSource _serviceQuestionnaireDataSource;
        private readonly IQuestionnaireDataSourceOption _option;
        public QuestionnaireDataSourceController(IQuestionnaireDataSource questionnaireDataSource, IQuestionnaireDataSourceOption option)
        {
            _serviceQuestionnaireDataSource = questionnaireDataSource;
            _option = option;
        }
        // GET: api/<QuestionnaireDataSourceController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestionnaireDataSourceDTO>>> GetAll()
        {
            var dataSources = await _serviceQuestionnaireDataSource.GetAllQuestionnaireDataSource();
            return Ok(dataSources);
        }

        // GET api/<QuestionnaireDataSourceController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionnaireDataSourceDTO>> Get(int id)
        {
            var result = await _serviceQuestionnaireDataSource.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST api/<QuestionnaireDataSourceController>
        [HttpPost]
        public async Task<ActionResult<QuestionnaireDataSourceDTO>> Create(QuestionnaireDataSourceDTO model)
        {
            var created = await _serviceQuestionnaireDataSource.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = created.ID }, created);
        }

        // PUT api/<QuestionnaireDataSourceController>/5
        [HttpPut("{id}/desactiver")]
        public async Task<IActionResult> Desactiver(int id)
        {
            var result = await _serviceQuestionnaireDataSource.DesactiveAsync(id);
            if (!result)
                return NotFound("Source de données introuvable");

            return Ok();
        }
        // PUT api/<QuestionnaireDataSourceController>/5
        [HttpPut("{id}/activer")]
        public async Task<IActionResult> Activer(int id)
        {
            var result = await _serviceQuestionnaireDataSource.ActiveAsync(id);
            if (!result)
                return NotFound("Source de données introuvable");

            return Ok();
        }

        // DELETE api/<QuestionnaireDataSourceController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var canDelete = await _serviceQuestionnaireDataSource.CanDeleteAsync(id);
            if (!canDelete)
                return BadRequest("Impossible de supprimer : cette source de données est utilisée par au moins une question.");

            await _serviceQuestionnaireDataSource.DeleteAsync(id);
            return Ok();
        }
        // GET: api/QuestionnaireDataSource/5/options
        [HttpGet("{id}/options")]
        public async Task<ActionResult<List<QuestionnaireDataSourceOptions>>> GetOptions(int id)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var options = await _serviceQuestionnaireDataSource.GetOptionsByDataSourceIdAsync(id);

            if (options == null || !options.Any())
                return NotFound($"Aucune option trouvée pour la source de données {id}.");

            return Ok(options);
        }
        [HttpGet("{id}/optionsActive")]
        public async Task<ActionResult<List<QuestionnaireDataSourceOptions>>> GetOptionsActive(int id)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var options = await _serviceQuestionnaireDataSource.GetActiveOptionsByDataSourceIdAsync(id);

            if (options == null || !options.Any())
                return NotFound($"Aucune option trouvée pour la source de données {id}.");

            return Ok(options);
        }
        [HttpPost("save")]
        public async Task<ActionResult<QuestionnaireDataSourceDTO>> Save([FromBody] QuestionnaireDataSourceDTO dto)
        {
            if (dto == null)
                return BadRequest("Les données envoyées sont invalides");

            try
            {
                var result = await _serviceQuestionnaireDataSource.SaveAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur: {ex.Message}");
            }
        }
        [HttpPost("{dataSourceId}/options")]
        public async Task<ActionResult<QuestionnaireDataSourceOptions>> AddOption(int dataSourceId, [FromBody] QuestionnaireDataSourceOptionsDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.DisplayText))
                return BadRequest("L'option est invalide");

            var option = await _option.AddOptionAsync(dataSourceId, dto.DisplayText);

            return CreatedAtAction(nameof(AddOption), new { id = option.ID }, option);
        }
        [HttpPut("options/{optionId}/desactiver")]
        public async Task<ActionResult<bool>> DesactiverOption(int optionId)
        {
            var result = await _option.DesactiverOptionAsync(optionId);

            if (!result)
                return NotFound($"Option avec ID {optionId} introuvable");

            return Ok(true);
        }
        [HttpPut("options/{optionId}/activer")]
        public async Task<ActionResult<bool>> ActiverOption(int optionId)
        {
            var result = await _option.ActiverOptionAsync(optionId);

            if (!result)
                return NotFound($"Option avec ID {optionId} introuvable");

            return Ok(true);
        }

    }
}
