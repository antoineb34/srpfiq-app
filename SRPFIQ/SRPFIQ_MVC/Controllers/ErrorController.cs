using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
public class ErrorController : Controller
{
    [HttpGet]
    [Route("Error/404")]
    public IActionResult Page404()
    {
        Response.StatusCode = 404;
        return View();
    }

    [HttpGet]
    [Route("Error/AccessDenied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }
}
