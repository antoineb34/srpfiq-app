using AutoMapper;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.MappingProfiles
{
    public class QuestionnaireAnswersProfile : Profile
    {
        public QuestionnaireAnswersProfile()
        {
            CreateMap<QuestionnaireAnswersViewModel, QuestionnaireAnswersDTO>();
            CreateMap<QuestionnaireAnswersDTO, QuestionnaireAnswersViewModel>();
        }
    }
}
