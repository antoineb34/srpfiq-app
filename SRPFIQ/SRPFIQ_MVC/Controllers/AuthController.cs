using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;

namespace SRPFIQ_MVC.Controllers
{
    public sealed class AuthController(IAuthService authService, ITokenStoreService tokens) : Controller
    {
        private readonly IAuthService _auth = authService;
        private readonly ITokenStoreService _tokens = tokens;

        [HttpGet, AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            UserLoginResponseDTO? res = await _auth.LoginAsync(model);
            if (res is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            if (res.RequiresPasswordReset)
                return RedirectToAction("ChangePassword", "Users");

            return Redirect("/");
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _tokens.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
