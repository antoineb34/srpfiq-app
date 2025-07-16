using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Interfaces.maternalExperiences;

namespace SRPFIQ_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaternalExperiencesController : Controller
    {
        private readonly IMaternalExperiencesService _maternalExperiencesService;
        public MaternalExperiencesController(IMaternalExperiencesService maternalExperiencesService)
        {
            _maternalExperiencesService = maternalExperiencesService ?? throw new ArgumentNullException(nameof(maternalExperiencesService));
        }

        // GET: MaternalExperiencesController
        [HttpGet]
        public async Task<ActionResult>Index()
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetAllAsync();
            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Details/5
        [HttpGet("MaternalExperiences/detail")]
        public async Task<ActionResult> Details(int id)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperiencesService == null) return NotFound();
            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Create
        [HttpGet("MaternalExperiences/create")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: MaternalExperiencesController/Create
        [HttpPost("MaternalExperiences/create")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaternalExperiencesDTO maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _maternalExperiencesService.CreateAsync(maternalExperience);
                return RedirectToAction(nameof(Index));
            }
           
            return View();
        }

        // GET: MaternalExperiencesController/Edit/5
        [HttpGet("MaternalExperiences/edit/{id}")]

        public async Task<ActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maternalExperience = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MaternalExperiencesController/Edit/5
        [HttpPut("MaternalExperiences/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MaternalExperiencesDTO maternalExperience)
        {
            if (ModelState.IsValid)
            {
                await _maternalExperiencesService.UpdateAsync(id, maternalExperience);

                return RedirectToAction(nameof(Edit));
            }
            return View(maternalExperience);
        }

        // GET: MaternalExperiencesController/Delete/5
        [HttpGet("MaternalExperiences/delete")]
        public async Task<ActionResult>Delete(int id)
        {
            if (id == null) return NotFound();
            var maternalExperience = await _maternalExperiencesService.GetByIdAsync(id);
            if (maternalExperience == null) return NotFound();
            return View(maternalExperience);
        }

        // POST: MaternalExperiencesController/Delete/5
        [HttpDelete("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmDelete(int id)
        {
            var maternalExperience = await _maternalExperiencesService.GetByIdAsync(id);
            return RedirectToAction(nameof(Index), "api/MaternalExperiences");
        }
    }
}
