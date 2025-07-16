using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.Interfaces.MedicalNotes;

namespace SRPFIQ_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalNotesController : Controller
    {
        private readonly IMedicalNotesService _MedicalNotesService;
        public MedicalNotesController(IMedicalNotesService MedicalNotesService)
        {
            _MedicalNotesService = MedicalNotesService ?? throw new ArgumentNullException(nameof(MedicalNotesService));
        }

        // GET: MedicalNotesController
        [HttpGet]
        public async Task<ActionResult>Index()
        {
            var MedicalNotesService = await _MedicalNotesService.GetAllAsync();
            return View(MedicalNotesService);
        }

        // GET: MedicalNotesController/Details/5
        [HttpGet("api/MedicalNotes/detail")]
        public async Task<ActionResult> Details(int id)
        {
            var MedicalNotesService = await _MedicalNotesService.GetByIdAsync(id);
            if (MedicalNotesService == null) return NotFound();
            return View(MedicalNotesService);
        }

        // GET: MedicalNotesController/Create
        [HttpGet("api/MedicalNotes/create")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: MedicalNotesController/Create
        [HttpPost("api/MedicalNotes/create")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MedicalNotesDTO maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.CreateAsync(maternalExperience);
                return RedirectToAction(nameof(Index));
            }
           
            return View();
        }

        // GET: MedicalNotesController/Edit/5
        [HttpGet("api/MedicalNotes/edit/{id}")]

        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _MedicalNotesService.GetByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MedicalNotesController/Edit/5
        [HttpPut("api/MedicalNotes/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MedicalNotesDTO maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _MedicalNotesService.UpdateAsync(id, maternalExperience);

                return RedirectToAction(nameof(Edit));
            }
            return View(maternalExperience);
        }

        // GET: MedicalNotesController/Delete/5
        [HttpGet("api/MedicalNotes/delete")]
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null) return NotFound();
            var maternalExperience = await _MedicalNotesService.GetByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MedicalNotesController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var maternalExperience = await _MedicalNotesService.GetByIdAsync(id);
            return RedirectToAction(nameof(Index), "api/MedicalNotes");
        }
    }
}
