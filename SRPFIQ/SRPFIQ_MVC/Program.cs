using SRPFIQ_MVC.Extensions;
using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Services;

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
                          policy.WithOrigins(apiBaseUrl)
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
builder.Services.AddHttpClient<IQuestionnaireService, QuestionnaireService>(client => client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("APIUrl")));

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
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
