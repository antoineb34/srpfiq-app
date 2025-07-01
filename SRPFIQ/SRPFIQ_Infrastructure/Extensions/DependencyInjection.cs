using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_Infrastructure.Data;
using SRPFIQ_Infrastructure.Repositories;

namespace SRPFIQ_Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            // Register your DbContext
            services.AddDbContext<SRPFIQContext>(options =>
                options.UseSqlServer(connectionString));

            // Register generic repository
            services.AddScoped(typeof(IRepositoryCRUD<>), typeof(RepositoryCRUD<>));

            return services;
        }
    }
}
