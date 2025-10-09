using SRPFIQ_MVC.Interfaces;
using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Interfaces.Requests;
using SRPFIQ_MVC.Services;
using SRPFIQ_MVC.Services.Requests;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;


namespace SRPFIQ_MVC.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddExternalApiServices(this IServiceCollection services, string apiBaseUrl, string clientName)
        {
            services.AddHttpContextAccessor();

            services.AddTransient<JwtAttachHandler>();
            services.AddHttpClient(clientName, c =>
            {
                c.BaseAddress = new Uri(apiBaseUrl);
            })
            .AddHttpMessageHandler<JwtAttachHandler>();

            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddScoped<IApiClientService, ApiClientService>();

            services.AddScoped<IResourcesService, ResourcesService>();
            services.AddScoped<IResourceCategoriesService, ResourceCategoriesService>();
            services.AddScoped<IResourceCitiesService, ResourceCitiesService>();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenStoreService, TokenStoreService>();

            services.AddScoped<IMedicalNoteService, MedicalNoteService>();
            services.AddScoped<IMaternalExperiencesService, MaternalExperiencesService>();
            services.AddScoped<IMaternalExperiencesThemesService, MaternalExperiencesThemesService>();
            services.AddScoped<IBirthPlacesService, BirthPlacesService>();
            services.AddScoped<IMedicalTransferReasonsService, MedicalTransferReasonsService>();

            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IRequestNoteService, RequestNoteService>();
            services.AddScoped<IMeetingsService, MeetingsService>();

            services.AddScoped<IQuestionnaireService, QuestionnaireService>();
            services.AddScoped<IQuestionnaireAnswerService, QuestionnaireAnswerService>();
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IQuestionnaireDataSource, QuestionnaireDataSourceService>();

            return services;
        }
    }
}
