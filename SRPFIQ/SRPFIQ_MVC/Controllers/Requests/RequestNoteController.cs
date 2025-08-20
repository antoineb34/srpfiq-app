using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.Requests;

namespace SRPFIQ_MVC.Controllers
{
    public class RequestNoteController : Controller
    {
        private readonly IRequestNoteService _requestNoteService;

        public RequestNoteController(IRequestNoteService requestNoteService)
        {
            _requestNoteService = requestNoteService;
        }

        // GET: RequestNote
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var notes = await _requestNoteService.GetAllAsync(start, limit);
            return View(notes);
        }

        // GET: RequestNote/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var note = await _requestNoteService.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // GET: RequestNote/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RequestNote/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestNoteViewModel note)
        {
            if (!ModelState.IsValid) return View(note);

            await _requestNoteService.CreateAsync(note);
            return RedirectToAction(nameof(Index));
        }

        // GET: RequestNote/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _requestNoteService.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // POST: RequestNote/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestNoteViewModel note)
        {
            if (!ModelState.IsValid) return View(note);

            await _requestNoteService.UpdateAsync(id, note);
            return RedirectToAction(nameof(Index));
        }

        // GET: RequestNote/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _requestNoteService.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // POST: RequestNote/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _requestNoteService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

