using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Resources;
using System.Linq;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace SRPFIQ_MVC.Controllers
{
    [Authorize]
    public class ResourcesController : Controller
    {
        private readonly IResourcesService _resourcesService;
        private readonly IResourceCategoriesService _resourceCategoriesService; 
        private readonly IResourceCitiesService _resourceCitiesService;

        public ResourcesController(IResourcesService resourcesService, IResourceCategoriesService resourceCategoriesService, IResourceCitiesService resourceCitiesService)
        {
            _resourcesService = resourcesService ?? throw new ArgumentNullException(nameof(resourcesService));
            _resourceCategoriesService = resourceCategoriesService;
            _resourceCitiesService = resourceCitiesService;
        }

        // GET: Resources
        public async Task<IActionResult> Index(int start = 0, int limit = 10)
        {
            var ressourcesCategories = await _resourceCategoriesService.GetAllAsync();
            ViewBag.Services = ressourcesCategories;

            var resourcesCities = await _resourceCitiesService.GetAllAsync();
            ViewBag.Quartiers = resourcesCities;

            var resourcesBus = await _resourcesService.GetAllAsync(0,9999);
            var distinctBus = resourcesBus.Items
                .Where(r => !string.IsNullOrWhiteSpace(r.BusNearby)) // ignore null/vides
                .SelectMany(r => r.BusNearby.Split(';', StringSplitOptions.RemoveEmptyEntries)) // éclate les valeurs
                .Select(b => b.Trim()) // nettoie les espaces
                .Distinct() // supprime les doublons
                .OrderBy(b=>
                { 
                    // Extraire partie numérique au début
                    var match = System.Text.RegularExpressions.Regex.Match(b, @"^(\d+)");
                    if (match.Success && int.TryParse(match.Value, out int num))
                        return num;
                    return int.MaxValue; // Si pas de partie numérique, on le met à la fin
                })
                .ThenBy(b =>
                 {
                     // Extraire la partie non numérique (suffixe)
                     var match = System.Text.RegularExpressions.Regex.Match(b, @"^\d+(\D*)");
                     return match.Groups[1].Value; // ex: "A" dans "801A"
                 })
                .ToList();

            ViewBag.Bus = distinctBus;

            IFormCollection form;
            if (Request.Method == "POST" && Request.HasFormContentType)
            {
                form = Request.Form;
                var service = form["service"];
                var quartier = form["quartier"];
                var bus = form["bus"];

                var resources = await _resourcesService.GetSearchAsync(form, start, limit);
                return View(resources);
            }
            else
            {
                form = new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
                    { "service", HttpContext.Session.GetString("Service") ?? "" },
                    { "quartier", HttpContext.Session.GetString("Quartier") ?? "" },
                    { "bus", HttpContext.Session.GetString("Bus") ?? "" }
                });
                var resources = await _resourcesService.GetSearchAsync(form, start, limit);
                return View(resources);
            }
        }

        [Authorize(Roles = "5")]
        // GET: Resources/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Cities = (await _resourcesService.GetAllCitiesAsync())
                .Where(c=>c.Active)
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.Categories = (await _resourcesService.GetAllCategoriesAsync())
                .Where(c=>c.Active)
                .OrderBy(c => c.Name)
                .ToList();

            return View(new ResourceCreateViewModel());
        }

        // POST: Resources/Create
        [Authorize(Roles = "5")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ResourceCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Cities = await _resourcesService.GetAllCitiesAsync();
                ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();
                TempData["Toast.Message"] = $"La ressource « {model.Name} » n'a pas pu être ajouté.";
                TempData["Toast.Type"] = "danger";
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.BusinessHoursJson))
            {
                try
                {
                    var rows = JsonSerializer.Deserialize<List<ScheduleRow>>(model.BusinessHoursJson) ?? new();

                    foreach (var r in rows)
                    {
                        var (oh, om) = ParseHm(r.opening);
                        var (ch, cm) = ParseHm(r.closing);

                        var open = new TimeOnly(oh, om);
                        var close = new TimeOnly(ch, cm);

                        foreach (var d in r.days ?? Enumerable.Empty<int>())
                        {
                            model.BusinessHours.Add(new ResourceBusinessHoursViewModel
                            {
                                DayOfWeek = d,
                                OpeningTime = open,
                                ClosingTime = close
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Erreur lors du traitement des horaires : " + ex.Message);
                    ViewBag.Cities = await _resourcesService.GetAllCitiesAsync();
                    ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();
                    return View(model);
                }
            }

            var nouvelleRessource = await _resourcesService.CreateAsync(model);
            TempData["Toast.Message"] = nouvelleRessource != null
                 ? $"La ressource « {nouvelleRessource.Name} » a été ajoutée"
                 : $"La ressource « {model.Name} » n'a pas pu être ajoutée.";
            TempData["Toast.Type"] = nouvelleRessource != null ? "success" : "danger";
            return RedirectToAction(nameof(Index));
        }

        // GET: Resources/Edit/5
        [Authorize(Roles = "5")]
        public async Task<IActionResult> Edit(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();

            ViewBag.Cities = (await _resourcesService.GetAllCitiesAsync()).Where(c => c.Active || c.ID == resource.IdResourceCity).OrderBy(c => c.Name).ToList() ;
            ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();

            var editModel = new ResourceEditViewModel
            {
                Id = resource.Id,
                Name = resource.Name,
                PhoneNumber = resource.PhoneNumber,
                IdResourceCity = resource.IdResourceCity,
                Address = resource.Address,
                BusNearby = resource.BusNearby,
                ResourceCategoryIds = resource.ResourceCategories?.Select(c => c.ID).ToList() ?? new List<int>(),
                BusinessHours = resource.BusinessHours ?? new List<ResourceBusinessHoursViewModel>()
            };

            var payload = (editModel.BusinessHours ?? new List<ResourceBusinessHoursViewModel>())
                .Select(h => new {
                    dayOfWeek = h.DayOfWeek,
                    openingTime = h.OpeningTime.ToString("HH:mm"),
                    closingTime = h.ClosingTime.ToString("HH:mm")
                });

            var json = JsonSerializer.Serialize(payload);
            var b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            ViewBag.ExistingSchedulesB64 = b64;

            return View(editModel);
        }

        // POST: Resources/Edit/5
        [Authorize(Roles = "5")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ResourceEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Cities = await _resourcesService.GetAllCitiesAsync();
                ViewBag.Categories = await _resourcesService.GetAllCategoriesAsync();
                return View(model);
            }

            model.BusinessHours ??= new List<ResourceBusinessHoursViewModel>();

            if (!string.IsNullOrWhiteSpace(model.BusinessHoursJson))
            {
                var rows = JsonSerializer.Deserialize<List<ScheduleRow>>(model.BusinessHoursJson) ?? new();
                model.BusinessHours = new List<ResourceBusinessHoursViewModel>();

                foreach (var r in rows)
                {
                    var (oh, om) = ParseHm(r.opening);
                    var (ch, cm) = ParseHm(r.closing);

                    var open = new TimeOnly(oh, om);
                    var close = new TimeOnly(ch, cm);

                    foreach (var d in r.days.Distinct())
                    {
                        model.BusinessHours.Add(new ResourceBusinessHoursViewModel
                        {
                            DayOfWeek = d,
                            OpeningTime = open,
                            ClosingTime = close
                        });
                    }
                }
            }

            model.ResourceCategoryIds ??= new List<int>();

            var ressource = await _resourcesService.UpdateAsync(id, model);
            TempData["Toast.Message"] = ressource != null
                 ? $"La ressource « { ressource.Name} » a été modifiée"
                 : $"La ressource « {model.Name} » n'a pas pu être modifiée.";
            TempData["Toast.Type"] = ressource != null ? "success" : "danger";
            return RedirectToAction(nameof(Index));
        }

        // GET: Resources/Details/5
        [Authorize(Roles = "5")]
        public async Task<IActionResult> Details(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();
            return View(resource);
        }

        // GET: Resources/Delete/5
        [Authorize(Roles = "5")]
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _resourcesService.GetByIdAsync(id);
            if (resource == null) return NotFound();
            return View(resource);
        }

        [HttpGet]
        public IActionResult ResetSearch()
        {
            _resourcesService.ResetSearch();
            return RedirectToAction("Index");
        }

        // POST: Resources/Delete/5
        [Authorize(Roles = "5")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _resourcesService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // ====== Helpers internes ======

        /// <summary>
        /// Représentation d’une ligne d’horaire envoyée par le JS (Create/Edit).
        /// opening/closing au format "HH:mm", days = [0..6].
        /// </summary>
        // Classe interne pour désérialiser les horaires envoyés par le JS
        private class ScheduleRow
        {
            public string opening { get; set; } = "";
            public string closing { get; set; } = "";
            public List<int> days { get; set; } = new();
        }

        /// <summary>
        /// Transforme "HH:mm" en (hour, minute)
        /// </summary>
        // Helper local : transforme "HH:mm" en (hour, minute)
        private static (int h, int m) ParseHm(string hhmm)
        {
            var parts = hhmm.Split(':', StringSplitOptions.RemoveEmptyEntries);
            return (int.Parse(parts[0]), int.Parse(parts[1]));
        }
    }
}



