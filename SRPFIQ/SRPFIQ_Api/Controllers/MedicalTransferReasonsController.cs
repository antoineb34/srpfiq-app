using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MedicalTransferReasonsDTO;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_Api.Controllers
{
    [Authorize(Roles = "1,2,5")]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalTransferReasonsController : ControllerBase
    {
        private readonly IMedicalTransferReasonsService _medicalTransferReasonsService;

        public MedicalTransferReasonsController(IMedicalTransferReasonsService medicalTransferReasonsService)
        {
            _medicalTransferReasonsService = medicalTransferReasonsService ?? throw new ArgumentNullException(nameof(medicalTransferReasonsService));
        }

        // GET: MedicalTransferReasonsController
        [HttpGet]
        public async Task<ActionResult>GetAll()
        {
            var medicalTransferReasonsService = await _medicalTransferReasonsService.GetAllAsync();
            
            return Ok(medicalTransferReasonsService);
        }

        // GET: MedicalTransferReasonsController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var medicalTransferReasonsService = await _medicalTransferReasonsService.GetByIdAsync(id);
            if (medicalTransferReasonsService == null) return NotFound();
            return Ok(medicalTransferReasonsService);
        }

        // POST: MedicalTransferReasonsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MedicalTransferReasonsDTO medicalTransferReasonsService)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdMedicalTransferReasonsService = await _medicalTransferReasonsService.CreateAsync(medicalTransferReasonsService);

            return CreatedAtAction(nameof(GetById), new { id = createdMedicalTransferReasonsService.ID }, createdMedicalTransferReasonsService);
        }

        // POST: MedicalTransferReasonsController/Edit/5
        [HttpPut("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MedicalTransferReasonsDTO medicalTransferReasonsService)
        {

           var existingMedicalTransferReasons= await _medicalTransferReasonsService.GetByIdAsync(id);

            if (existingMedicalTransferReasons == null)
                return NotFound();

            await _medicalTransferReasonsService.UpdateAsync(id, medicalTransferReasonsService);
            return NoContent();
        }

        // POST: MedicalTransferReasonsController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var medicalTransferReasonsService = await _medicalTransferReasonsService.GetByIdAsync(id);
            if (medicalTransferReasonsService == null)
                return NotFound();

            await _medicalTransferReasonsService.DeleteAsync(id);
            return NoContent();
        }
    }
}
