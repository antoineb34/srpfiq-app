using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Services;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;
using SRPFIQ_ApplicationCore.Services.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Services.Requests;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using Microsoft.AspNetCore.Identity;
using SRPFIQ_ApplicationCore.Interfaces.Meeting;
using SRPFIQ_ApplicationCore.Services.Meeting;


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
            services.AddScoped<IResourceCategoriesService, ResourceCategoriesService>();
            services.AddScoped<IResourceCitiesService, ResourceCitiesService>();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            services.AddScoped<IQuestionnaireService, QuestionnaireService>();
            services.AddScoped<IQuestionnaireAnswerService, QuestionnaireAnswerService>();
            services.AddScoped<IQuestionnaireQuestionService, QuestionnaireQuestionService>();
            services.AddScoped<IQuestionnaireDataSource, QuestionnaireDataSourceService>();
            services.AddScoped<IQuestionnaireDataSourceOption, QuestionnaireDataSourceOptionService>();
            services.AddScoped<IQuestionDisplayService, QuestionDisplayService>();

            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IRequestNoteService, RequestNoteService>();
            services.AddScoped<IMeetingsService, MeetingsService>();
            return services;
        }
    }
}
