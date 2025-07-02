namespace SRPFIQ_MVC.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddHttpClient(); // registers IHttpClientFactory
            services.AddScoped<ApiClient>(); // register your ApiClient service

            // Add other services here too
            return services;
        }
    }
}
