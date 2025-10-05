using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Models.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SRPFIQ_MVC.Controllers
{
    public class AuthController(IAuthService authService) : Controller
    {
        private readonly IAuthService _authService = authService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginAsync(model);
            if (user is null || string.IsNullOrEmpty(user.Token))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(user.Token);

            var userIdStr = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                ModelState.AddModelError(string.Empty, "Token invalide.");
                return View(model);
            }

            bool mustChange = jwtToken.Claims.Any(c => c.Type == "MustChangePassword" && c.Value == "True");
            bool isAdmin = jwtToken.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "5");

            Response.Cookies.Append("JWTToken", user.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddSeconds(user.ExpiresIn)
            });

            if (mustChange)
                return RedirectToAction("ChangePassword", "Users", new { id = userId });

            if (isAdmin)
                return RedirectToAction("Search", "Request");

            return RedirectToAction("Index", "Request");
        }

        [Authorize]
        [HttpGet]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("JWTToken");
            return RedirectToAction("Login");
        }
    }
}
