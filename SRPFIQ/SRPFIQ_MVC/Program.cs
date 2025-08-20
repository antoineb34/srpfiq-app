using SRPFIQ_MVC.Extensions;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Services;
using SRPFIQ_MVC.Services.Requests;

var builder = WebApplication.CreateBuilder(args);

string apiBaseUrl = builder.Configuration.GetValue<string>("ApiSettings:BaseUrl") ?? throw new Exception("oops");
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddExternalApiServices(apiBaseUrl);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:5146")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IRequestNoteService, RequestNoteService>();
builder.Services.AddScoped<IApiClientService, ApiClientService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseCors(MyAllowSpecificOrigins);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
