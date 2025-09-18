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
            services.AddDbContext<SRPFIQContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped(typeof(IRepositoryCRUD<>), typeof(RepositoryCRUD<>));

            return services;
        }
    }
}
