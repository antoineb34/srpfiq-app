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

// Add services to the container.
builder.Services.AddControllers();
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
        ctx.ProblemDetails.Instance ??= http.Request.Path;
        ctx.ProblemDetails.Status ??= http.Response.StatusCode;
        ctx.ProblemDetails.Extensions["traceId"] = http.TraceIdentifier;
        ctx.ProblemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;

        if (builder.Environment.IsDevelopment())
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ClockSkew = TimeSpan.FromMinutes(5)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = ctx => { ctx.HandleResponse(); throw new UnauthorizedAccessException("Invalid or missing token."); },
            OnForbidden = ctx => { throw new InvalidOperationException("You do not have permission to access this resource."); }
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



builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("ConnexionDB") ?? throw new Exception("Bad boy."));
builder.Services.AddAppCore();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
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
        context.Response.ContentType = "application/problem+json";

        var pds = context.RequestServices.GetRequiredService<IProblemDetailsService>();
        await pds.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Status = status,
                Title  = ReasonPhrases.GetReasonPhrase(status),
                Detail = ex?.Message
            }
        });
    });
});

app.UseStatusCodePages(async sc =>
{
    var http = sc.HttpContext;
    var status = http.Response.StatusCode;

    http.Response.ContentType = "application/problem+json";

    var title = ReasonPhrases.GetReasonPhrase(status);
    var detail = status switch
    {
        404 => "The requested resource was not found.",
        405 => "The HTTP method is not allowed for this endpoint.",
        _ => "An error occurred while processing your request."
    };

    var pds = http.RequestServices.GetRequiredService<IProblemDetailsService>();
    await pds.WriteAsync(new ProblemDetailsContext
    {
        HttpContext = http,
        ProblemDetails =
        {
            Status = status,
            Title  = title,
            Detail = detail
        }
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
