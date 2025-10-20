using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using SRPFIQ_MVC.Extensions;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

string apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new Exception("Missing configuration: 'ApiSettings:BaseUrl' is required but not found.");

string clientName = builder.Configuration["ApiSettings:ClientName"]
    ?? throw new Exception("Missing configuration: 'ApiSettings:ClientName' is required but not found.");

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));
});

// Ajouter le service de session
builder.Services.AddDistributedMemoryCache(); // necessaire pour stocker la session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // duree de vie de la session
    options.Cookie.HttpOnly = true;                // securite
    options.Cookie.IsEssential = true;             // requis pour GDPR
});
builder.Services.AddExternalApiServices(apiBaseUrl, clientName);

// Add HttpContextAccessor for ApiClientService
builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins(apiBaseUrl)
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

//Gestion des acces selon les roles utilisateurs
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("MamanRelais", p => p.RequireAuthenticatedUser().RequireRole("1"))
    .AddPolicy("Doulas", p => p.RequireAuthenticatedUser().RequireRole("2"))
    .AddPolicy("Gardienne", p => p.RequireAuthenticatedUser().RequireRole("3"))
    .AddPolicy("NavigatriceNumerique", p => p.RequireAuthenticatedUser().RequireRole("4"))
    .AddPolicy("SuperMamanRelais", p => p.RequireAuthenticatedUser().RequireRole("5"));


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["srpfiq.at"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            },

            OnChallenge = ctx =>
            {
                if (!ctx.HttpContext.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.HandleResponse();
                    ctx.Response.Redirect("/Auth/Login");
                }
                return Task.CompletedTask;
            },
            OnForbidden = ctx =>
            {
                if (!ctx.HttpContext.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.Redirect("/Error/AccessDenied");
                }
                return Task.CompletedTask;
            }
        };

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new Exception("Missing JWT secret key in configuration: 'Jwt:Key' is required."))),
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//gestion page 404
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;

    if (response.StatusCode == 404 &&
        !context.HttpContext.Request.Path.StartsWithSegments("/api"))
    {
        response.Redirect("/Error/404");
    }
});

// activer session
app.UseSession();

app.UseCors(MyAllowSpecificOrigins);


app.UseAuthentication();
//app.UseMiddleware<RoleAccessMiddleware>();

app.UseAuthorization();

app.MapGet("/", (HttpContext ctx) =>
{
    var u = ctx.User;

    if (u?.Identity?.IsAuthenticated == true)
    {
        if (u.IsInRole("5")) return Results.Redirect("/Request/IndexSearch");
        return Results.Redirect("/Request/Index");
    }

    return Results.Redirect("/Auth/Login");
}).AllowAnonymous();


app.MapControllerRoute(
    name: "requestDetail",
    pattern: "Request/Details/{idRequest}",
    defaults: new { controller = "Request", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
