using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using System.Reflection;

namespace SRPFIQ_ApplicationCore.Extensions
{
    public static class DependencyInjection
    {
        // Extension method to register AppCore dependencies and AutoMapper profiles
        public static IServiceCollection AddAppCore(this IServiceCollection services)
        {
            // Register all AutoMapper profiles in this assembly (AppCore)
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
