using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginAsync(model);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            // Store authentication data in session
            HttpContext.Session.SetString("JWTToken", user.Token);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserId", user.UserId);
            
            if (user.Roles != null)
            {
                HttpContext.Session.SetString("UserRoles", string.Join(",", user.Roles));
            }

            // Debug: Show what was stored
            Console.WriteLine("=== LOGIN SESSION DEBUG ===");
            Console.WriteLine($"Session ID: {HttpContext.Session.Id}");
            Console.WriteLine($"JWT Token stored: {user.Token.Substring(0, 20)}...");
            Console.WriteLine($"Username stored: {user.Username}");
            Console.WriteLine($"UserId stored: {user.UserId}");
            Console.WriteLine($"Roles stored: {string.Join(",", user.Roles ?? new List<string>())}");
            Console.WriteLine("===========================");

            return RedirectToAction("Index", "Users");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            // Clear session data
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
