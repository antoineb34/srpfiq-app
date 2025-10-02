using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Interfaces;
using System.Net.Http;

namespace SRPFIQ_MVC.Controllers
{
    public class QuestionnaireDataSourceController : Controller
    {
        private readonly IQuestionnaireDataSource _questionnaireDataSource;
        public QuestionnaireDataSourceController(IQuestionnaireDataSource questionnaireDataSource)
        {
            _questionnaireDataSource = questionnaireDataSource;
        }
        // GET: QuestionnaireDataSourceController
        public async Task<IActionResult> Index()
        {
            var dataSourceDTO = await _questionnaireDataSource.GetAllQuestionnaireDataSource();
            return View(dataSourceDTO);
        }

        // GET: QuestionnaireDataSourceController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: QuestionnaireDataSourceController/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new QuestionnaireDataSourceDTO
            {
                CreatedDate = DateTime.Now
            };
            return View(model);
        }

        // POST: QuestionnaireDataSourceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionnaireDataSourceDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var created = await _questionnaireDataSource.CreateAsync(dto);
            if (created != null)
                return RedirectToAction(nameof(Index)); 

            ModelState.AddModelError("", "Erreur lors de la création.");
            return View(dto);
        }

        // POST: QuestionnaireDataSourceController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] = "ID de la source de données invalide.";
                return RedirectToAction(nameof(Index));
            }

            await _questionnaireDataSource.DeleteAsync(id);

            TempData["Success"] = "Source de données supprimée avec succès.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(int id)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var success = await _questionnaireDataSource.DesactiverAsync(id);

            if (!success)
            {
                TempData["Error"] = "Impossible de désactiver la source de données.";
            }
            else
            {
                TempData["Success"] = "Source de données désactivée avec succès.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(int id)
        {
            if (id <= 0)
                return BadRequest("ID invalide.");

            var success = await _questionnaireDataSource.ActiverAsync(id);

            if (!success)
            {
                TempData["Error"] = "Impossible de désactiver la source de données.";
            }
            else
            {
                TempData["Success"] = "Source de données activée avec succès.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Manage(int id)
        {
            if (id <= 0) return BadRequest("ID de source de données invalide.");

            var datasource = await _questionnaireDataSource.GetByIdAsync(id);
            if (datasource == null) return NotFound();

            var options = await _questionnaireDataSource.GetOptionsByDataSourceIdAsync(id);

            var vm = new QuestionnaireDataSourceDTO
            {
                ID = datasource.ID,
                Name = datasource.Name,
                Active = datasource.Active,
                CreatedDate = datasource.CreatedDate,
                Options = options,
                PeutEtreSupprime = datasource.PeutEtreSupprime
            };

            return View(vm);
        }

        //[HttpPost]
        //public async Task<IActionResult> AddOption(int id, string newOption)
        //{
        //    if (!string.IsNullOrWhiteSpace(newOption))
        //    {
        //        await _questionnaireDataSource.AddOptionAsync(id, newOption);
        //    }
        //    return RedirectToAction("Manage", new { id });
        //}
        [HttpPost]
        public async Task<IActionResult> AddOption(int id, string newOption)
        {
            if (string.IsNullOrWhiteSpace(newOption))
            {
                TempData["Error"] = "L'option ne peut pas être vide.";
                return RedirectToAction("Manage", new { id });
            }

            try
            {
                // Appel au service MVC qui va appeler l'API
                var result = await _questionnaireDataSource.AddOptionAsync(id, newOption);

                if (result != null)
                {
                    TempData["Success"] = "Option ajoutée avec succès.";
                }
                else
                {
                    TempData["Error"] = "Erreur lors de l'ajout de l'option.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur : {ex.Message}";
            }

            return RedirectToAction("Manage", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> DesactiverOption(int id, int idDataSource)
        {
            await _questionnaireDataSource.DesactiverOptionAsync(id);
            return RedirectToAction("Manage", new { id = idDataSource });
        }

        [HttpPost]
        public async Task<IActionResult> ActiverOption(int id, int idDataSource)
        {
            await _questionnaireDataSource.ActiverOptionAsync(id);
            return RedirectToAction("Manage", new { id = idDataSource });
        }

        [HttpPost]
        public async Task<IActionResult> Save(QuestionnaireDataSourceDTO model)
        {
            await _questionnaireDataSource.SaveAsync(model);
            return RedirectToAction("Index");
        }
    }
}
