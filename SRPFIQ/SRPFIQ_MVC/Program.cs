using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SRPFIQ_ApplicationCore.MappingProfiles;
using SRPFIQ_MVC.Extensions;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Middleware;
using SRPFIQ_MVC.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

string apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new Exception("Missing configuration: 'ApiSettings:BaseUrl' is required but not found.");

string clientName = builder.Configuration["ApiSettings:ClientName"]
    ?? throw new Exception("Missing configuration: 'ApiSettings:ClientName' is required but not found.");

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAutoMapper(typeof(QuestionnaireProfile).Assembly);

// Ajouter le service de session
builder.Services.AddDistributedMemoryCache(); // nécessaire pour stocker la session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // durée de vie de la session
    options.Cookie.HttpOnly = true;                // sécurité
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


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["JWTToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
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
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new Exception("Missing JWT secret key in configuration: 'Jwt:Key' is required.")))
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

// activer session
app.UseSession();

app.UseCors(MyAllowSpecificOrigins);


app.UseAuthentication();
app.UseMiddleware<RoleAccessMiddleware>();

app.UseAuthorization();

app.MapControllerRoute(
    name: "requestDetail",
    pattern: "Request/Details/{idRequest}",
    defaults: new { controller = "Request", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
