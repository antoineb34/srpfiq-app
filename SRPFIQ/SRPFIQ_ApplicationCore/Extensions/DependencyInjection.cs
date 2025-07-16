using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using System.Reflection;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Services;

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
            services.AddScoped<IResourcesService, ResourcesService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
