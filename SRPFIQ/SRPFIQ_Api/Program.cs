using SRPFIQ_Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_Infrastructure.Extensions;
using SRPFIQ_ApplicationCore.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration
    .AddJsonFile("appsettings.Development.Local.json", optional: true, reloadOnChange: true);
// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<SRPFIQContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnexionDB"),
    x => x.MigrationsAssembly("SRPFIQ_Infrastructure")
));

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        var http = ctx.HttpContext;
        var env = builder.Environment;

        ctx.ProblemDetails.Instance ??= http.Request.Path;
        ctx.ProblemDetails.Status ??= http.Response.StatusCode;
        ctx.ProblemDetails.Title ??= ReasonPhrases.GetReasonPhrase(ctx.ProblemDetails.Status ?? 500);
        ctx.ProblemDetails.Type ??= $"https://api.SRPFIQ.com/errors/{ctx.ProblemDetails.Status}";

        ctx.ProblemDetails.Extensions["traceId"] = http.TraceIdentifier;
        ctx.ProblemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

        if (!ctx.ProblemDetails.Extensions.ContainsKey("code"))
        {
            var code = ctx.ProblemDetails.Status switch
            {
                StatusCodes.Status401Unauthorized => "invalid_token",
                StatusCodes.Status403Forbidden => "forbidden",
                StatusCodes.Status404NotFound => "not_found",
                StatusCodes.Status405MethodNotAllowed => "method_not_allowed",
                _ => "error"
            };
            ctx.ProblemDetails.Extensions["code"] = code;
        }

        if (env.IsDevelopment())
        {
            var ex = http.Features.Get<IExceptionHandlerFeature>()?.Error;
            if (ex is not null)
            {
                ctx.ProblemDetails.Extensions["exception"] = new
                {
                    type = ex.GetType().FullName,
                    message = ex.Message
                };
            }
        }
    };
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ClockSkew = TimeSpan.FromMinutes(2)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async ctx =>
            {
                ctx.HandleResponse();

                var http = ctx.HttpContext;
                http.Response.StatusCode = StatusCodes.Status401Unauthorized;
                http.Response.ContentType = "application/problem+json; charset=utf-8";
                http.Response.Headers.WWWAuthenticate =
                    @"Bearer error=""invalid_token"", error_description=""Invalid or missing token.""";
                http.Response.Headers.CacheControl = "no-store";
                http.Response.Headers.Pragma = "no-cache";

                var pds = http.RequestServices.GetRequiredService<IProblemDetailsService>();
                await pds.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = http,
                    ProblemDetails =
                    {
                        Status = 401,
                        Title = "Unauthorized",
                        Detail = "Invalid or missing token.",
                        Type = "https://api.SRPFIQ.com/errors/401"
                    }
                });
            },
            OnForbidden = async ctx =>
            {
                var http = ctx.HttpContext;
                http.Response.StatusCode = StatusCodes.Status403Forbidden;
                http.Response.ContentType = "application/problem+json; charset=utf-8";
                http.Response.Headers.CacheControl = "no-store";
                http.Response.Headers.Pragma = "no-cache";

                var pds = http.RequestServices.GetRequiredService<IProblemDetailsService>();
                await pds.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = http,
                    ProblemDetails =
                    {
                        Status = 403,
                        Title = "Forbidden",
                        Detail = "You do not have permission to access this resource.",
                        Type = "https://api.SRPFIQ.com/errors/403",
                        Extensions = { ["code"] = "forbidden" }
                    }
                });
            }
        };
    });


builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SRPFIQ API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT with Bearer scheme. Paste ONLY the token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddScoped<SRPFIQ_ApplicationCore.Interfaces.Requests.IRequestService, SRPFIQ_ApplicationCore.Services.Requests.RequestService>();
builder.Services.AddScoped<SRPFIQ_ApplicationCore.Interfaces.Requests.IRequestNoteService, SRPFIQ_ApplicationCore.Services.Requests.RequestNoteService>();




builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("ConnexionDB") ?? throw new Exception("Bad boy."));
builder.Services.AddAppCore();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var env = app.Environment;
        var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var status = ex switch
        {
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            ArgumentException or FormatException => StatusCodes.Status400BadRequest,
            NotImplementedException => StatusCodes.Status501NotImplemented,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        if (status is 401 or 403)
        {
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers.Pragma = "no-cache";
            if (status == 401 && !context.Response.Headers.ContainsKey("WWW-Authenticate"))
            {
                context.Response.Headers.WWWAuthenticate =
                    @"Bearer error=""invalid_token"", error_description=""Unauthorized.""";
            }
        }

        var pds = context.RequestServices.GetRequiredService<IProblemDetailsService>();
        await pds.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Status = status,
                Title  = ReasonPhrases.GetReasonPhrase(status),
                Detail = env.IsDevelopment()
                         ? ex?.Message
                         : (status == 500 ? "An unexpected error occurred." : null),
                Type   = $"https://api.SRPFIQ.com/errors/{status}"
            }
        });
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
