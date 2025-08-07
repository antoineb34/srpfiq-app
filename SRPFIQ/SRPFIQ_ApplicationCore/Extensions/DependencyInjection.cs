using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using System.Reflection;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Services;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.Extensions
{
    public static class DependencyInjection
    {
        // Extension method to register AppCore dependencies and AutoMapper profiles
        public static IServiceCollection AddAppCore(this IServiceCollection services)
        {
            // Register all AutoMapper profiles in this assembly (AppCore)
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddScoped<IMedicalNotesService, MedicalNotesService>();
            services.AddScoped<IMaternalExperiencesService, MaternalExperiencesService>();
            services.AddScoped<IMaternalExperiencesThemesService, MaternalExperiencesThemesService>();
            services.AddScoped<IBirthPlacesService, BirthPlacesService>();
            services.AddScoped<IMedicalTransferReasonsService, MedicalTransferReasonsService>();
            services.AddScoped<IResourcesService, ResourcesService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
