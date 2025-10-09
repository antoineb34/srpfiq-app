namespace SRPFIQ_MVC.Middleware
{
    using Microsoft.AspNetCore.Http;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class RoleAccessMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleAccessMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var user = context.User;
            var path = context.Request.Path.Value.ToLower();

            if (path.StartsWith("/api"))
            {
                await _next(context);
                return;
            }

            string[] authEnough = { "/request/index", "/request/details", "/requestnote/index", "/requestnote/createcleaner", "/requestnote/create", "/requestnote/edit", "/requestnote/details", "/resources/index", "/auth/login", "/auth/logout", "/users/changepassword", "/auth/forgotpassword" };
            
            int idUser = user.Identity.IsAuthenticated ? Int32.Parse(user?.FindFirst(ClaimTypes.NameIdentifier)?.Value):0;

            bool mustChange = user.Identity.IsAuthenticated ? user.Claims.Any(c => c.Type == "MustChangePassword" && c.Value == "True") : false;

            if(mustChange && (path != "/users/changepassword" && path != "/" && path != "/auth/logout") && context.Request.Method == "GET")
            {
                context.Response.Redirect($"/users/changepassword?id={idUser}");
                return;
            }
            // Si non authentifié, rediriger vers login
            if (((!user.Identity.IsAuthenticated) && path != "/") && context.Request.Method == "GET")
            {
                context.Response.Redirect("/");
                return;
            }
            else if (user.Identity.IsAuthenticated && path == "/" && context.Request.Method == "GET")
            {
                context.Response.Redirect("/Request/Index");
                return;
            }

            // Récupérer les rôles (ex: claim "Role" ou via IsInRole)
             var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

            // Rôle 5 = accès total
            if (roles.Contains("5") || (!user.Identity.IsAuthenticated && path == "/") || (user.Identity.IsAuthenticated && authEnough.Any(p => path.StartsWith(p))) )
            {
                AddNoCacheHeaders(context);
                await _next(context);
                return;
            }

            var commonPathsRole1And2 = new[]
            {
                "/request/changestatusrequest",
                "/meetings/create",
                "/meetings/details",
                "/meetings/edit",
                "/questionnaires/remplir",
                "/questionnaires/edit",
                "/maternalexperiences/create",
                "/maternalexperiences/edit",
                "/maternalexperiences/details"
            };


            // Règles d'accès pour les autres rôles
            var accessRules = new Dictionary<string, string[]>
            {
                { "1", commonPathsRole1And2.Concat(new[] {"/questionnaireanswers/details"}).ToArray() },
                { "2", commonPathsRole1And2.Concat(new[] {"/medicalnotes/create","/medicalnotes/edit"}).ToArray() },
            };

            foreach (var role in roles)
            {
                if (accessRules.TryGetValue(role, out var allowedPaths))
                {
                    if (allowedPaths.Any(p => path.StartsWith(p)))
                    {
                        AddNoCacheHeaders(context);
                        await _next(context);
                        return;
                    }
                }
            }

            context.Response.Redirect("/auth/logout");
        }

        private void AddNoCacheHeaders(HttpContext context)
        {
            context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
            context.Response.Headers["Pragma"] = "no-cache";
            context.Response.Headers["Expires"] = "0";
        }

    }
}
