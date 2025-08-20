using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Services;

namespace SRPFIQ_MVC.Extensions
{
    public static class ServiceCollectionExtensions
    {

        public static IServiceCollection AddExternalApiServices(this IServiceCollection services, string apiBaseUrl, string clientName)
        {
            services.AddHttpClient(clientName, c =>
            {
                c.BaseAddress = new Uri(apiBaseUrl);
            });

            services.AddScoped<IApiClientService, ApiClientService>();
            services.AddScoped<IResourcesService, ResourcesService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IMedicalNoteService, MedicalNoteService>();
            services.AddScoped<IMaternalExperiencesService, MaternalExperiencesService>();
            services.AddScoped<IMaternalExperiencesThemesService, MaternalExperiencesThemesService>();
            services.AddScoped<IBirthPlacesService, BirthPlacesService>();
            services.AddScoped<IMedicalTransferReasonsService, MedicalTransferReasonsService>();


            return services;
        }
    }
}
