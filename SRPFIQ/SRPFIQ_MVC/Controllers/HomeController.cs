using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models;
using System.Diagnostics;

namespace SRPFIQ_MVC.Controllers
{
    public class HomeController(ILogger<HomeController> logger, IApiClientService apiClient) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly IApiClientService _apiClient = apiClient;

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
