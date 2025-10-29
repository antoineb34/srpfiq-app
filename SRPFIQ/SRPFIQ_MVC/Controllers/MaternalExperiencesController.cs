using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Services;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Models.MaternalExperiences;
using SRPFIQ_MVC.Services;
using static SRPFIQ_MVC.Services.Requests.RequestService;
namespace SRPFIQ_MVC.Controllers
{
    [Authorize(Roles = "1,2,5")]
    public class MaternalExperiencesController : Controller
    {
        private readonly IMaternalExperiencesService _maternalExperiencesService;
        private readonly IBirthPlacesService _birthPlaces;
        private readonly IMedicalTransferReasonsService _medicalTransferReason;
        private readonly IMaternalExperiencesThemesService _maternalExperiencesThemes;
        private readonly IRequestService _requestService;


        public MaternalExperiencesController(IMaternalExperiencesService maternalExperiencesService, IBirthPlacesService birthPlacesService, IMedicalTransferReasonsService medicalTransferReason, IMaternalExperiencesThemesService maternalExperiencesThemes, IRequestService requestService)
        {
            _maternalExperiencesService = maternalExperiencesService ?? throw new ArgumentNullException(nameof(maternalExperiencesService));
            _birthPlaces = birthPlacesService ?? throw new ArgumentNullException(nameof(birthPlacesService));
            _medicalTransferReason = medicalTransferReason ?? throw new ArgumentNullException(nameof(medicalTransferReason));
            _maternalExperiencesThemes = maternalExperiencesThemes ?? throw new ArgumentNullException(nameof(maternalExperiencesThemes));
            _maternalExperiencesThemes = maternalExperiencesThemes;
            _requestService = requestService;
        }

        // GET: MaternalExperiencesController
        public async Task<ActionResult> Index(int idRequest)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetAllMaternalExperiencesByIdRequestAsync(idRequest);
            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReason = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.PreNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
            ViewBag.PostNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();
            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var maternalExperiencesService = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            if (maternalExperiencesService == null) return NotFound();

            var access = await _requestService.RequestAccessManagement(_requestService, maternalExperiencesService.IdRequest, User, "details");

            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");
            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");
            if (access == AccessCheckCode.RedirectAction)
                return RedirectToAction("Edit", "MaternalExperiences", new { id });

            var folioNumber = (await _requestService.GetByIdAsync(maternalExperiencesService.IdRequest))?.FolioNumber;

            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.PreNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetMaternalExperiencesThemesByIdRequestAsync(maternalExperiencesService.IdRequest, true);
            ViewBag.PostNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetMaternalExperiencesThemesByIdRequestAsync(maternalExperiencesService.IdRequest, false);
            ViewBag.FolioNumber = folioNumber;

            return View(maternalExperiencesService);
        }

        // GET: MaternalExperiencesController/Create
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var idRequest = HttpContext.Session.GetInt32("IdRequest") ?? 0;
            var maternalExperiences = await _maternalExperiencesService.GetAllMaternalExperiencesByIdRequestAsync(idRequest);
            if (maternalExperiences != null)
                return RedirectToAction("AccessDenied", "Error");

            var createMaternalExperiences = new MaternalExperiencesViewModel { IdRequest = idRequest };
            var folioNumber = (await _requestService.GetByIdAsync(idRequest))?.FolioNumber;

            ViewBag.FolioNumber = folioNumber;
            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.PreNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
            ViewBag.PostNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();

            var access = await _requestService.RequestAccessManagement(_requestService, idRequest, User, "create");

            return access switch
            {
                AccessCheckCode.NotFound => RedirectToAction("404", "Error"),
                AccessCheckCode.AccessDenied => RedirectToAction("AccessDenied", "Error"),
                _ => View("Create", createMaternalExperiences) // Ok
            };
        }

        // POST: MaternalExperiencesController/Create
        [HttpPost]
        public async Task<ActionResult> Create(MaternalExperiencesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                maternalExperience.MaternalExperiencesThemes = new List<MaternalExperiencesThemesViewModel>();
                // Boucle sur les thèmes prénatals
                if (maternalExperience.SelectedPreNatalThemeIDs != null)
                {
                    foreach (var themeID in maternalExperience.SelectedPreNatalThemeIDs)
                    {
                        maternalExperience.MaternalExperiencesThemes.Add(new MaternalExperiencesThemesViewModel
                        {
                            ID = themeID,
                        });
                    }
                }

                // Boucle sur les thèmes postnatals
                if (maternalExperience.SelectedPostNatalThemeIDs != null)
                {
                    foreach (var themeID in maternalExperience.SelectedPostNatalThemeIDs)
                    {
                        maternalExperience.MaternalExperiencesThemes.Add(new MaternalExperiencesThemesViewModel
                        {
                            ID = themeID,
                        });
                    }
                }

                try
                {
                    await _maternalExperiencesService.CreateMaternalExperiencesAsync(maternalExperience);
                    TempData["Toast.Message"] = "Votre expérience maternelle a été ajoutée.";
                    TempData["Toast.Type"] = "success";
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur ! Votre expérience maternelle n'a pas pu être ajoutée.";
                    TempData["Toast.Type"] = "danger";

                    return View(maternalExperience);
                }

                HttpContext.Session.Remove("IdRequest");
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = maternalExperience.IdRequest }, fragment: "maternalExperiences");
            }

            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.PreNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
            ViewBag.PostNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();
            return View(maternalExperience);
        }

        // GET: MaternalExperiencesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var maternalExperience = await _maternalExperiencesService.GetMaternalExperiencesByIdAsync(id);
            if (maternalExperience == null) return RedirectToAction("404", "Error");

            var access = await _requestService.RequestAccessManagement(_requestService, maternalExperience.IdRequest, User, "edit");

            if (access == AccessCheckCode.NotFound)
                return RedirectToAction("404", "Error");
            if (access == AccessCheckCode.AccessDenied)
                return RedirectToAction("AccessDenied", "Error");
            if (access == AccessCheckCode.RedirectAction)
                return RedirectToAction("Details", "MaternalExperiences", new { id });

            var folioNumber = (await _requestService.GetByIdAsync(maternalExperience.IdRequest))?.FolioNumber;

            ViewBag.FolioNumber = folioNumber;
            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.PreNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
            ViewBag.PostNatalMaternalExperiencesThemes = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();
            return View(maternalExperience);
        }

        // POST: MaternalExperiencesController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, MaternalExperiencesViewModel maternalExperience)
        {
            if (ModelState.IsValid)
            {
                maternalExperience.MaternalExperiencesThemes = new List<MaternalExperiencesThemesViewModel>();
                // Boucle sur les thèmes prénatals
                if (maternalExperience.SelectedPreNatalThemeIDs != null)
                {
                    foreach (var themeID in maternalExperience.SelectedPreNatalThemeIDs)
                    {
                        maternalExperience.MaternalExperiencesThemes.Add(new MaternalExperiencesThemesViewModel
                        {
                            ID = themeID,
                        });
                    }
                }

                // Boucle sur les thèmes postnatals
                if (maternalExperience.SelectedPostNatalThemeIDs != null)
                {
                    foreach (var themeID in maternalExperience.SelectedPostNatalThemeIDs)
                    {
                        maternalExperience.MaternalExperiencesThemes.Add(new MaternalExperiencesThemesViewModel
                        {
                            ID = themeID,
                        });
                    }
                }

                try
                {
                    var updated = await _maternalExperiencesService.UpdateMaternalExperiencesAsync(id, maternalExperience);
                    TempData["Toast.Message"] = $"L'expérience maternelle a été mise à jour.";
                    TempData["Toast.Type"] = "success";
                }
                catch (KeyNotFoundException)
                {
                    TempData["Toast.Message"] = $"L'expérience maternelle n'a pas été trouvée.";
                    TempData["Toast.Type"] = "danger";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["Toast.Message"] = "Erreur lors de la mise à jour.";
                    TempData["Toast.Type"] = "danger";

                    ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
                    ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
                    ViewBag.MaternalExperiencesThemesPreNatal = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
                    ViewBag.MaternalExperiencesThemesPostNatal = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();
                    return View(maternalExperience);
                }
                return RedirectToAction(actionName: "Detail", controllerName: "Request", routeValues: new { idRequest = maternalExperience.IdRequest }, fragment: "maternalExperiences");
            }

            ViewBag.BirthPlaces = await _birthPlaces.GetBirthPlacesAsync();
            ViewBag.MedicalTransferReasons = await _medicalTransferReason.GetMedicalTransferReasonsAsync();
            ViewBag.MaternalExperiencesThemesPreNatal = await _maternalExperiencesThemes.GetPreNatalMaternalExperiencesThemesAsync();
            ViewBag.MaternalExperiencesThemesPostNatal = await _maternalExperiencesThemes.GetPostNatalMaternalExperiencesThemesAsync();
            return View(maternalExperience);
        }
    }
}