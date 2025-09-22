using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SRPFIQ_ApplicationCore.Entites;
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
        public IActionResult Login()
        {
            var roles = User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            bool mustChangePassword = User.Claims.Any(c => c.Type == "MustChangePassword" && c.Value == "True");

            if (User.Identity?.IsAuthenticated == true)
            {
                if(!mustChangePassword)
                {
                    if (roles.Contains("5"))
                    {
                        return RedirectToAction("Search", "Request");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Request");
                    }
                }
                else
                {
                    //mettre chemin vers page changement mot de passe
                    return RedirectToAction("Index", "Request");
                }
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginViewModel model)
        {
            bool mustChangePassword = User.Claims.Any(c => c.Type == "MustChangePassword" && c.Value == "True");

            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginAsync(model);

            if (user == null || string.IsNullOrEmpty(user.Token))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            Response.Cookies.Append("JWTToken", user.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddSeconds(user.ExpiresIn)
            });

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(user.Token);
            
            var roles = jwtToken.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (!mustChangePassword)
            {
                if (roles.Contains("5"))
                {
                    return RedirectToAction("Search", "Request");
                }
                else
                {
                    return RedirectToAction("Index", "Request");
                }
            }
            else
            {
                //mettre chemin vers page changement mot de passe
                return RedirectToAction("Index", "Request");
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("JWTToken");
            return RedirectToAction("Login");
        }
    }
}
